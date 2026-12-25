using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Displays player health as full, half, and empty hearts.
/// </summary>
public sealed class PlayerHearthsUI : MonoBehaviour
{
    private const int PointsPerHeart = 2;

    [SerializeField] 
    private UnityEngine.UI.Image heartPrefab;

    [SerializeField] 
    private Sprite fullHeart;

    [SerializeField] 
    private Sprite halfHeart;

    [SerializeField] 
    private Sprite emptyHeart;

    [SerializeField, Min(0f)] 
    private float heartStepDelay = 0.1f;

    private readonly List<UnityEngine.UI.Image> hearts = new List<UnityEngine.UI.Image>();

    private Health health;
    private int displayedHealth;
    private float nextHeartStepTime;

    
    // Update is called once per frame
    void Update()
    {
        if (health == null || displayedHealth == 0)
        {
            return;
        }

        UpdateHearts();
        PulseLastFilledHeart();
    }

    /// <summary>
    /// Updates the slots for maximum health and advances one slot toward current health.
    /// </summary>
    private void UpdateHearts()
    {
        int maxHealth = health.MaxHealth;
        int heartCount = GetHeartCount(maxHealth);

        if (heartCount != hearts.Count)
        {
            ResizeGrid(heartCount);
            displayedHealth = Mathf.Min(displayedHealth, maxHealth);
            RefreshHearts();
        }

        int targetHealth = health.CurrentHealth;
        
        if (displayedHealth == targetHealth || Time.unscaledTime < nextHeartStepTime)
        {
            return;
        }

        int heartIndex = targetHealth < displayedHealth
            ? (displayedHealth - 1) / PointsPerHeart
            : displayedHealth / PointsPerHeart;

        int pointsBeforeHeart = heartIndex * PointsPerHeart;
        int fill = Mathf.Clamp(targetHealth - pointsBeforeHeart, 0, PointsPerHeart);

        displayedHealth = pointsBeforeHeart + fill;
        nextHeartStepTime = Time.unscaledTime + heartStepDelay;

        RefreshHearts();
    }

    /// <summary>
    /// Matches the number of images to the player's maximum heart count.
    /// </summary>
    private void ResizeGrid(int heartCount)
    {
        while (hearts.Count < heartCount)
        {
            hearts.Add(Instantiate(heartPrefab, transform, false));
        }

        while (hearts.Count > heartCount)
        {
            int lastIndex = hearts.Count - 1;
            hearts[lastIndex].gameObject.SetActive(false);
            Destroy(hearts[lastIndex].gameObject);
            hearts.RemoveAt(lastIndex);
        }
    }

    /// <summary>
    /// Updates each sprite and resets the scale of the previous pulsing heart.
    /// </summary>
    private void RefreshHearts()
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            int fill = displayedHealth - i * PointsPerHeart;

            hearts[i].sprite = fill switch
            {
                >= PointsPerHeart => fullHeart,
                1 => halfHeart,
                _ => emptyHeart
            };

            hearts[i].rectTransform.localScale = Vector3.one;
        }
    }

    /// <summary>
    /// Gently scales the last full or half heart around its center.
    /// </summary>
    private void PulseLastFilledHeart()
    {
        if (displayedHealth == 0)
        {
            return;
        }

        int lastIndex = (displayedHealth - 1) / PointsPerHeart;
        float scale = 1.34f - 0.06f * Mathf.Cos(Time.unscaledTime * 2f * Mathf.PI);

        hearts[lastIndex].rectTransform.localScale = new Vector3(scale, scale, 1f);
    }

    /// <summary>
    /// Converts health points to heart slots, rounding up for a half heart.
    /// </summary>
    private static int GetHeartCount(int points)
    {
        return Mathf.CeilToInt(points / (float)PointsPerHeart);
    }

    /// <summary>
    /// Init class method.
    /// </summary>
    /// <param name="playerHealth"></param>
    public void Init(Health playerHealth)
    {
        if (playerHealth == null || heartPrefab == null)
        {
            return;
        }

        health = playerHealth;
        displayedHealth = health.CurrentHealth;
        nextHeartStepTime = 0f;

        ResizeGrid(GetHeartCount(health.MaxHealth));
        RefreshHearts();
    }
}
