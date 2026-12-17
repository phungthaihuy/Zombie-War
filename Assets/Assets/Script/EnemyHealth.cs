using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public event Action<int> OnHealthChange;

    public int health;
    public int maxHealth;

    private void Start()
    {
        //health = 200;
        maxHealth = health;
    }


    public int GetHealth()
    {
        return health;
    }

    public void Damage(int damegeAmout)
    {
        health -= damegeAmout;
        OnHealthChange?.Invoke(health);
    }
    private void Update()
    {
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
