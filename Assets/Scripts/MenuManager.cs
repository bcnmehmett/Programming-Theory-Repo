using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField]
    private GameObject menuButtons;
    [SerializeField]
    private GameObject instructionsPanel;

    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void ShowInstructions()
    {
        SetInstructionsVisible(true);
    }

    public void HideInstructions()
    {
        SetInstructionsVisible(false);
    }
    
    // Abstraction
    private void SetInstructionsVisible(bool visible)
    {
        menuButtons.SetActive(!visible); // durumu tam tersine çevirir.
        instructionsPanel.SetActive(visible);
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

}
