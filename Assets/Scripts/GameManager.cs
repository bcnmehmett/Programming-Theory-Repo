using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int goalScore = 30;

    // ENCAPSULATION: only valid positive rewards can update the score.
    public int Score { get; private set; }
    public int GoalScore => goalScore;
    public bool GameWon => Score >= goalScore;

    public void AddScore(int amount)
    {
        if (amount > 0) Score += amount;
    }

    public void RestartGame() => SceneManager.LoadScene("GameScene");
    public void ReturnToMenu() => SceneManager.LoadScene("MainMenu");
}
