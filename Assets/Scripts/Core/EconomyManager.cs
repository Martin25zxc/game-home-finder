using System;
using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance { get; private set; }
    [SerializeField] private long balance = 0;
    public event Action<long> OnBalanceChanged;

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

    public long GetBalance() => balance;

    public void Add(long amount)
    {
        balance += amount;
        OnBalanceChanged?.Invoke(balance);
    }
    public bool TrySpend(long cost)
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
