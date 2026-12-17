using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarUI : MonoBehaviour
{
    //[SerializeField] Player playerHealth;
    [SerializeField] Image healthBar;
    private float hpNormalized;
    // Start is called before the first frame update
    void Start()
    {
        Player.Instance.OnHealthChange += Instance_OnHealthChange;
    }

    private void Instance_OnHealthChange(int hp)
    {
        if (hp >= 0)
        {
            hpNormalized = (float)hp / Player.Instance.maxHP;
            healthBar.fillAmount = hpNormalized;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
