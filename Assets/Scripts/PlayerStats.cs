using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Combat")]
    [SerializeField] private int damage = 25;

    public int GetDamage()
    {
        return damage;
    }

    public void IncreaseDamage(int amount)
    {
        damage += amount;

        Debug.Log("Урон игрока: " + damage);
    }
}