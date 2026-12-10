using UnityEngine;

public class PlayerHurt : MonoBehaviour
{
    // Inspector Values
    [SerializeField] PlayerHealthBar healthBar;

    
    // === API === //
    public void Hurt(int damage=1)
    {
        int currHP = healthBar.currHealth;
        if (currHP <= 0)
            return;
        
        for (int i = 1; i <= damage; i++)
        {
            int vaildIndex = currHP - i;
            if (vaildIndex < 0) return;
            
            healthBar.healthPoints[vaildIndex].SetActive(false);
            healthBar.currHealth--;
        }
    }

}
