using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ZombieHealthBarUI : MonoBehaviour
{
    [SerializeField] EnemyHealth enemyHealth;
    [SerializeField] Image healthBar;

    private float healthNormalize;
    // Start is called before the first frame update
    void Start()
    {
        enemyHealth.OnHealthChange += EnemyHealth_OnHealthChange;
    }

    private void EnemyHealth_OnHealthChange(int health)
    {
        if (health > 0)
        {
            healthNormalize = (float)health / enemyHealth.maxHealth;
            healthBar.fillAmount = healthNormalize;
        }
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
