using System.Diagnostics;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Tracks an entity's health in whole points, with two points per heart.
/// </summary>
public sealed class Health : MonoBehaviour
{
    [SerializeField, Min(1)]
    private int maxHealth = 6;

     [SerializeField]
    private UnityEvent onHealthChanged = new UnityEvent();

    [SerializeField]
    private UnityEvent onDeath = new UnityEvent();

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;
    public bool IsDead => CurrentHealth == 0;

     /// <summary>
    /// Starts the entity at full health.
    /// </summary>
    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    /// <summary>
    /// Subtracts resolved damage from a living entity's health.
    /// </summary>
    public void ApplyDamage(int amount)
    {
        if (amount <= 0 || IsDead)
        {
            return;
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        bool diedFromThisHit = IsDead;

        onHealthChanged.Invoke();

        if (diedFromThisHit)
        {
            onDeath.Invoke();
        }
    }

    /// <summary>
    /// Restores a living entity's health up to its maximum.
    /// </summary>
    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead || CurrentHealth == MaxHealth)
        {
            return;
        }

        CurrentHealth += Mathf.Min(amount, MaxHealth - CurrentHealth);
        onHealthChanged.Invoke();
    }
}
