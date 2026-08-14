using UnityEngine;

public class Experience : MonoBehaviour
{
    [SerializeField] private int experienceValue = 10;

    public int GetValue()
    {
        return experienceValue;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerExperience playerExperience = other.GetComponent<PlayerExperience>();

            if (playerExperience != null)
            {
                playerExperience.AddExperience(experienceValue);
                Destroy(gameObject);
            }
        }
    }
}