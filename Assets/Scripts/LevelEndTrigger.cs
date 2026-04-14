using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEndTrigger : NetworkBehaviour
{
    public int pointsToAward = 100; 
    public string bushName = "Berry Bush"; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TriggerWinRpc(pointsToAward, bushName);
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void TriggerWinRpc(int points, string bush)
    {
        GameHandler.Instance.FinishGame(points, bush);
    }
}