using UnityEngine;

public class PlayerHeal : MonoBehaviour
{
    [SerializeField] PlayerHealthBar HealthBar;

    public void Heal()
    {
        if (HealthBar.currHealth >= HealthBar.maxHealth)
            return;
    
        HealthBar.healthPoints[HealthBar.currHealth].SetActive(true);
        HealthBar.currHealth++;
    }


}
