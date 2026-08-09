using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI resultTextMesh;
    [SerializeField] private Color winColor;
    [SerializeField] private Color loseColor;

    private void Start()
    {
        gameObject.SetActive(false);
        Debug.Log($"GameOverUI.Start: GameManager.Instance={(GameManager.Instance == null ? "NULL" : "ok")}");
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameWin += HandleGameWin;
            GameManager.Instance.OnGameStarted += HandleGameStarted;
        }
    }

    private void HandleGameStarted(object sender, System.EventArgs e)
    {
        Hide();
    }

    private void HandleGameWin(object sender, GameManager.OnGameWinEventArgs e)
    {
        Debug.Log($"GameOverUI.HandleGameWin fired. resultTextMesh={(resultTextMesh == null ? "NULL" : "ok")} localPlayerType={GameManager.Instance.GetLocalPlayerType()} winningPlayerType={e.winningPlayerType}");
        if (resultTextMesh == null)
        {
            return;
        }

        bool isLocalWinner = GameManager.Instance.GetLocalPlayerType() == e.winningPlayerType;
        resultTextMesh.color = isLocalWinner ? winColor : loseColor;
        resultTextMesh.text = isLocalWinner ? "You Win!" : "You Lose!";
        Show();
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
