using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class GameHandler : NetworkBehaviour
{
    public static GameHandler Instance { get; private set; }
    public event EventHandler OnStateChanged;

    public enum State
    {
        WaitingToStart,
        CountdownToStart,
        GamePlaying,
        GameFinished
    }

    private NetworkVariable<State> state = new NetworkVariable<State>(State.WaitingToStart);
    private NetworkVariable<float> countdownToStartTimer = new NetworkVariable<float>(5f);
    public int finalPointsAmount { get; private set; }
    public string finalBushName { get; private set; }
    public event EventHandler OnTeamWon;
    
    public bool IsGameFinished() => state.Value == State.GameFinished;
    public bool isLocalPlayerReady = false;
    
    private Dictionary<ulong, bool> playerReadyDictionary;

    private void Awake()
    {
        Instance = this;
        playerReadyDictionary = new Dictionary<ulong, bool>();
    }

    public override void OnNetworkSpawn()
    {
        state.OnValueChanged += (State previousValue, State newValue) =>
        {
            OnStateChanged?.Invoke(this, EventArgs.Empty);
            
            if (newValue == State.GamePlaying)
            {
                PlayerMovement[] allBears = FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None);
                foreach (PlayerMovement bear in allBears)
                {
                    bear.hasGameStarted = true;
                }
                if (IsServer && DataLogger.Instance != null) {
                    DataLogger.Instance.StartRecordingTimer();
                }
            }
        };
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SetPlayerReadyRpc(RpcParams rpcParams = default) 
    {
        playerReadyDictionary[rpcParams.Receive.SenderClientId] = true;

        bool allClientsReady = true;
        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds) 
        {
            if (!playerReadyDictionary.ContainsKey(clientId) || !playerReadyDictionary[clientId]) 
            {
                allClientsReady = false;
                break;
            }
        }

        if (allClientsReady) 
        {
            state.Value = State.CountdownToStart;
        }
    }

    private void Update()
    {
        if (!IsServer) return; 

        switch (state.Value)
        {
            case State.WaitingToStart:
                break;
                
            case State.CountdownToStart:
                countdownToStartTimer.Value -= Time.deltaTime;
                if (countdownToStartTimer.Value < 0f)
                {
                    state.Value = State.GamePlaying;
                }
                break;
                
            case State.GamePlaying:
                break;
        }
    }

    [SerializeField] private List<Transform> spawnPointList;

    public Vector3 GetSpawnPosition(ulong clientId)
    {
        int spawnIndex = (int)clientId % spawnPointList.Count;
        return spawnPointList[spawnIndex].position;
    }
    
    public bool IsGamePlaying() => state.Value == State.GamePlaying;
    public bool IsCountdownToStartActive() => state.Value == State.CountdownToStart;
    public float GetCountdownToStartTimer() => countdownToStartTimer.Value;
    
    public void FinishGame(int points, string bushName) 
    {
        if (IsServer) 
        {
            state.Value = State.GameFinished;
            
            if (DataLogger.Instance != null) {
                DataLogger.Instance.SaveData(bushName);
            }
            
            ShowResultsClientRpc(points, bushName);
        }
    }
    
    [ClientRpc]
    private void ShowResultsClientRpc(int points, string bushName)
    {
        finalPointsAmount = points;
        finalBushName = bushName;
        
        OnTeamWon?.Invoke(this, EventArgs.Empty);
    }
    
    private void Start()
    {
        if (Unity.Netcode.NetworkManager.Singleton != null)
        {
            Unity.Netcode.NetworkManager.Singleton.OnClientDisconnectCallback += OnPlayerDisconnected;
        }
    }

    private void OnDestroy()
    {
        if (Unity.Netcode.NetworkManager.Singleton != null)
        {
            Unity.Netcode.NetworkManager.Singleton.OnClientDisconnectCallback -= OnPlayerDisconnected;
        }
    }
    
    private void OnPlayerDisconnected(ulong clientId)
    {
        if (Unity.Netcode.NetworkManager.Singleton == null || !Unity.Netcode.NetworkManager.Singleton.IsListening)
        {
            return;
        }

        if (IsServer)
        {
            if (clientId != Unity.Netcode.NetworkManager.Singleton.LocalClientId)
            {
                ForceCloseGameClientRpc();
            }
        }
        else
        {
            if (clientId == Unity.Netcode.NetworkManager.ServerClientId)
            {
                Application.Quit();
            }
        }
    }
    
    public void SetLocalPlayerReady() 
    {
        isLocalPlayerReady = true;
        SetPlayerReadyRpc(); 
    }

    [ClientRpc]
    private void ForceCloseGameClientRpc()
    {
        if (Unity.Netcode.NetworkManager.Singleton != null)
        {
            Unity.Netcode.NetworkManager.Singleton.Shutdown();
        }
        
        Application.Quit();
    }
}