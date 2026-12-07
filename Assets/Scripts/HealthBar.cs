
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image healthFill;

    public void UpdateHealth(float currentHealth, float maxHealth)
    {
        if (healthFill == null || maxHealth <= 0)
            return;

        healthFill.fillAmount = Mathf.Clamp01(currentHealth / maxHealth);
    }
}
