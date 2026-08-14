using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    [SerializeField] private int experienceToNextLevel = 100;
    [SerializeField] private LevelUpManager levelUpManager;

    private int currentExperience = 0;
    private int currentLevel = 1;

    public void AddExperience(int amount)
    {
        currentExperience += amount;

        Debug.Log("Опыт: " + currentExperience + " / " + experienceToNextLevel);

        if (currentExperience >= experienceToNextLevel)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        currentLevel++;

        currentExperience -= experienceToNextLevel;

        experienceToNextLevel += 50;

        Debug.Log("LEVEL UP! Теперь уровень: " + currentLevel);

        levelUpManager.ShowLevelUp();
    }
}