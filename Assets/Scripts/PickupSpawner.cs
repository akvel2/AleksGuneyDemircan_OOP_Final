using UnityEngine;

// Places a health pickup at a random spot inside the screen every few seconds.

public class PickupSpawner : MonoBehaviour
{
    [SerializeField] private HealthPickup pickupPrefab;
    [SerializeField] private PlayerController player;
    [SerializeField] private float spawnInterval = 7f;
    [SerializeField] private float screenMargin = 1f;

    private float timer;
    private Camera mainCamera;

    private void Start()
    {
        timer = spawnInterval;
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (player == null || !player.IsAlive)
        {
            return;
        }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnPickup();
            timer = spawnInterval;
        }
    }

    private void SpawnPickup()
    {
        if (pickupPrefab == null || mainCamera == null)
        {
            return;
        }

        float halfHeight = mainCamera.orthographicSize - screenMargin;
        float halfWidth = mainCamera.orthographicSize * mainCamera.aspect - screenMargin;
        Vector2 center = mainCamera.transform.position;

        Vector2 position = center + new Vector2(
            Random.Range(-halfWidth, halfWidth),
            Random.Range(-halfHeight, halfHeight));

        Instantiate(pickupPrefab, position, Quaternion.identity);
    }
}
