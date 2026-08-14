using UnityEngine;

public class LevelUpManager : MonoBehaviour
{
    [SerializeField] private GameObject levelUpPanel;
    [SerializeField] private PlayerStats playerStats;

    public void ShowLevelUp()
    {
        levelUpPanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("LEVEL UP MENU");
    }

    public void HideLevelUp()
    {
        levelUpPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void UpgradeDamage()
    {
        playerStats.IncreaseDamage(10);

        HideLevelUp();
    }
}