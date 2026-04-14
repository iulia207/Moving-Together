using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataLogger : MonoBehaviour
{
    public static DataLogger Instance;

    public struct TrajectoryLog 
    {
        public string playerID;
        public float timestamp;
        public float posX;
        public float posY;
        public float posZ;
    }

    private List<TrajectoryLog> currentRunLogs = new List<TrajectoryLog>();
    private float gameStartTime;
    private bool hasSavedThisRun = false; 
    private bool goalReached = false; 
    
    public float recordInterval = 0.2f; 
    private Coroutine recordingCoroutine;

    private void Awake() 
    { 
        Instance = this; 
    }

    public void StartRecordingTimer() 
    {
        gameStartTime = Time.time;
        currentRunLogs.Clear();
        hasSavedThisRun = false;
        goalReached = false; 
        
        if (recordingCoroutine != null) StopCoroutine(recordingCoroutine);
        recordingCoroutine = StartCoroutine(RecordPositionsRoutine());
    }
    
    private IEnumerator RecordPositionsRoutine()
    {
        while (!hasSavedThisRun)
        {
            PlayerMovement[] allBears = FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None);
            float currentTime = Time.time - gameStartTime;

            foreach (PlayerMovement bear in allBears)
            {
                currentRunLogs.Add(new TrajectoryLog {
                    playerID = $"Player_{bear.OwnerClientId + 1}",
                    timestamp = currentTime,
                    posX = bear.transform.position.x,
                    posY = bear.transform.position.y,
                    posZ = bear.transform.position.z
                });
            }
            
            yield return new WaitForSeconds(recordInterval);
        }
    }

    public void SaveData(string goalBush) 
    {
        if (!hasSavedThisRun)
        {
            goalReached = true; 
            StartCoroutine(WriteToFileRoutine(goalBush));
        }
    }

    private void OnApplicationQuit()
    {
        if (!hasSavedThisRun && currentRunLogs.Count > 0)
        {
            ForceImmediateSave("Force_Quit_Early");
        }
    }

    private IEnumerator WriteToFileRoutine(string goalBush)
    {
        yield return new WaitForSeconds(0.5f); 
        ForceImmediateSave(goalBush);
    }

    private void ForceImmediateSave(string goalBush)
    {
        hasSavedThisRun = true;
        if (recordingCoroutine != null) StopCoroutine(recordingCoroutine); 

        float totalTime = Time.time - gameStartTime;

        string desktopPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop);
        string folderPath = desktopPath + "/BearStudyLogs";
        
        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

        int run = 1;
        string filePath;
        do {
            filePath = folderPath + $"/run_logs_{run}.csv";
            run++;
        } while (File.Exists(filePath));

        using (StreamWriter writer = new StreamWriter(filePath)) 
        {
            writer.WriteLine("--- RUN SUMMARY ---");
            writer.WriteLine("Total Time (seconds),Goal Bush,Goal Reached");
            
            string reachedText = goalReached ? "Yes" : "No";
            writer.WriteLine($"{totalTime.ToString("F2")},{goalBush},{reachedText}");
            
            writer.WriteLine("");
            writer.WriteLine("--- TRAJECTORY LOGS ---");
            
            writer.WriteLine("Player,Timestamp (s),Pos X,Pos Y,Pos Z");
            
            foreach(var log in currentRunLogs) 
            {
                writer.WriteLine($"{log.playerID},{log.timestamp.ToString("F2")},{log.posX.ToString("F2")},{log.posY.ToString("F2")},{log.posZ.ToString("F2")}");
            }
        }
        
        Debug.Log($"[DATA SAVED] Check your Desktop folder: {filePath}");
    }
}