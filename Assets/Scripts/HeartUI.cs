using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeartUI : MonoBehaviour
{
    public static HeartUI Instance; 
    public GameObject heartPrefab; // Prefab for the heart
    public List<Image> hearts; // List to hold references to heart images
    public Transform heartContainer; // UI panel/container to hold the hearts
    public float heartSpacing = 80f; // Increased space between each heart

    private Health playerHealth;

    void Start()
    {
        playerHealth = Health.instance;
        CreateHearts(playerHealth.maxHealth); // Initialize with max health hearts
    }

    // Creates hearts based on player's max health
    void CreateHearts(int maxHealth)
    {
        // Remove existing hearts if any
        foreach (var heart in hearts)
        {
            Destroy(heart.gameObject);
        }
        hearts.Clear();

        // Instantiate hearts and set them apart
        for (int i = 0; i < maxHealth; i++)
        {
            GameObject newHeart = Instantiate(heartPrefab, heartContainer);
            Image heartImage = newHeart.GetComponent<Image>();

            if (heartImage != null)
            {
                hearts.Add(heartImage);
            }

            // Adjust the position of the hearts based on index and spacing
            RectTransform heartRectTransform = newHeart.GetComponent<RectTransform>();
            if (heartRectTransform != null)
            {
                heartRectTransform.anchoredPosition = new Vector2(i * heartSpacing, 0); // Set X position with spacing
            }
        }
    }

    // Update hearts display based on current health
    public void UpdateHearts(int currentHealth)
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            // Set fill amount to 1 (full heart) if i is less than currentHealth, otherwise 0 (empty heart)
            hearts[i].fillAmount = i < currentHealth ? 1 : 0;
        }
    }
}
