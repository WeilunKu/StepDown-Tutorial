using UnityEngine;

public class PlayerHealthBar : MonoBehaviour
{
    public GameObject[] healthPoints;
    
    public int maxHealth, currHealth;

    void Start()
    {
        currHealth = healthPoints.Length;
        maxHealth = healthPoints.Length;
    }
}
