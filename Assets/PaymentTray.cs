using UnityEngine;

public class PaymentTray : MonoBehaviour
{
    [Header("Coffee Setup")]
    [Tooltip("Drag your coffee cup prefab here")]
    public GameObject coffeePrefab;

    [Tooltip("Empty GameObject marking where the coffee appears")]
    public Transform coffeeSpawnPoint;

    [Header("Pastry Setup")]
    [Tooltip("Drag your Donut, Cake Slice, Croissant, and Muffin prefabs here")]
    public GameObject[] pastryPrefabs;

    [Tooltip("Empty GameObject marking where the pastry appears")]
    public Transform pastrySpawnPoint;

    [Header("Settings")]
    [Tooltip("The Tag assigned to your money objects")]
    public string moneyTag = "Money";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(moneyTag))
        {
            // 1. Destroy the money object
            Destroy(other.gameObject);

            // 2. Spawn the coffee
            if (coffeePrefab != null && coffeeSpawnPoint != null)
            {
                Instantiate(coffeePrefab, coffeeSpawnPoint.position, coffeeSpawnPoint.rotation);
            }

            // 3. Pick and spawn a random pastry
            if (pastryPrefabs != null && pastryPrefabs.Length > 0 && pastrySpawnPoint != null)
            {
                int randomIndex = Random.Range(0, pastryPrefabs.Length);
                GameObject chosenPastry = pastryPrefabs[randomIndex];

                if (chosenPastry != null)
                {
                    Instantiate(chosenPastry, pastrySpawnPoint.position, pastrySpawnPoint.rotation);
                }
            }
        }
    }
    
}
