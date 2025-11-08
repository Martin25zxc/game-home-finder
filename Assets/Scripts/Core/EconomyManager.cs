using System;
using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance { get; private set; }
    [SerializeField] private float balance = 0;
    public event Action<float> OnBalanceChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        OnBalanceChanged?.Invoke(balance);
    }

    public float GetBalance() => balance;

    public void Add(float amount)
    {
        balance += amount;
        OnBalanceChanged?.Invoke(balance);
    }
    public bool TrySpend(float cost)
    {
        if (balance < cost)
            return false;
        else
        {
            Add(-cost);
            return true;
        }
    }
}
