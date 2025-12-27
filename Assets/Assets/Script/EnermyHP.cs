using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EnermyHP : MonoBehaviour
{
    public int maxHP = 3;
    private float currentHP;
    public Slider hpGauge;
    EnermyDeathEffect EnermyDeathEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHP = maxHP;
        EnermyDeathEffect = GetComponent<EnermyDeathEffect>();
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        
        if (currentHP < 0)
        {
            EnermyDeathEffect.OnDefeated();
            
        }
    }
    // Update is called once per frame
    void Update()
    {
        hpGauge.maxValue = maxHP;
        hpGauge.value = currentHP;
    }
}
