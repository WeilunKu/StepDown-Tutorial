using UnityEngine;

public class PlayerHeal : MonoBehaviour
{
    [SerializeField] PlayerHealthBar healthBar;

    public void Heal()
    {
        if (healthBar.currHealth >= healthBar.maxHealth)
            return;
    
        healthBar.healthPoints[healthBar.currHealth].SetActive(true);
        healthBar.currHealth++;
    }


}
