using UnityEngine;

public class PlayerHealthBar : MonoBehaviour
{
    public GameObject[] healthPoints;
    
    [HideInInspector]
    public int maxHealth, currHealth;

    void Awake()
    {
        Initialize();
    }
    
    
    // === Methods === //
    void Initialize()
    {
        currHealth = healthPoints.Length;
        maxHealth = healthPoints.Length;
    }
}
