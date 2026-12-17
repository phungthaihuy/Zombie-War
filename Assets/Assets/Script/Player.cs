using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    public event Action<int> OnHealthChange;
    public int hp = 200;
    public int maxHP;
    public bool IsDead => hp <= 0;

    [SerializeField] public GameObject assault;
    [SerializeField] public GameObject smg;

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        hp = Mathf.Max(0, hp - damage);
        OnHealthChange?.Invoke(hp);
        Debug.Log($"Player HP: {hp}");

        if (IsDead)
        {
            Debug.Log("Player is dead");
        }
    }
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        maxHP = hp;
    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        
    }
}
