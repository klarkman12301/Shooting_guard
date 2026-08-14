using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject GameOverText;
    [SerializeField] private GameObject RestartButton;

    private void Awake()
    {
        Instance = this;
    }

    public void GameOver()
    {
        Debug.Log("GameOver() вызван");

        GameOverText.SetActive(true);
        RestartButton.SetActive(true);


        Debug.Log("activeSelf = " + GameOverText.activeSelf);
        Debug.Log("activeInHierarchy = " + GameOverText.activeInHierarchy);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}