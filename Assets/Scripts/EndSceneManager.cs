using UnityEngine;
using TMPro; 

public class GameOverUI : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI pointsText;   
    public TextMeshProUGUI bushNameText; 

    private void Start()
    {
        GameHandler.Instance.OnTeamWon += GameHandler_OnTeamWon;
        
        gameObject.SetActive(false); 
    }

    private void GameHandler_OnTeamWon(object sender, System.EventArgs e)
    {
        ShowWinScreen();
    }

    private void ShowWinScreen()
    {
        gameObject.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        int earnedPoints = GameHandler.Instance.finalPointsAmount;
        string chosenBush = GameHandler.Instance.finalBushName;

        if (pointsText != null)
        {
            pointsText.text = earnedPoints.ToString(); 
        }

        if (bushNameText != null)
        {
            bushNameText.text = chosenBush.ToUpper(); 

            Color finalTextColor = Color.white; 
            switch (chosenBush.ToLower()) 
            {
                case "red":
                    ColorUtility.TryParseHtmlString("#CB3824FF", out finalTextColor); 
                    break;
                case "purple":
                    ColorUtility.TryParseHtmlString("#430D7D", out finalTextColor); 
                    break;
                default:
                    ColorUtility.TryParseHtmlString("#FFFFFF", out finalTextColor); 
                    break;
            }

            bushNameText.color = finalTextColor;
        }
    }

    public void QuitGame()
    {
        if (Unity.Netcode.NetworkManager.Singleton != null)
        {
            Unity.Netcode.NetworkManager.Singleton.Shutdown();
        }
        Application.Quit(); 
    }
}