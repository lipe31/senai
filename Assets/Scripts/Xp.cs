using UnityEngine;

public class Xp : MonoBehaviour
{
    public int level = 1;
    public float currentXP = 0f;
    public float xpToNextLevel = 100f;

    public float xpMultiplier = 1.5f; // aumenta a dificuldade por nível

    void Start()
    {
        Debug.Log("Level: " + level + " | XP: " + currentXP + "/" + xpToNextLevel);
    }

    public void AddXP(float amount)
    {
        currentXP += amount;
        Debug.Log("Ganhou XP: " + amount);

        CheckLevelUp();
    }

    void CheckLevelUp()
    {
        while (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        currentXP -= xpToNextLevel;
        level++;

        xpToNextLevel *= xpMultiplier;

        Debug.Log("SUBIU DE NÍVEL! Agora é nível: " + level);
    }
}