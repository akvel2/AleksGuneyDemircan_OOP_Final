using System.Collections.Generic;
using UnityEngine;

// Places a random pickup (HealthPack, Mine or ScoreOrb) inside the screen every few seconds.
// POLYMORPHISM: every live pickup is kept in ONE list of the base type, List<Pickup>,
// and the virtual Animate() is called on each. Each kind runs its own version.

public class PickupSpawner : MonoBehaviour
{
    [SerializeField] private Pickup[] pickupPrefabs;   // array of the base type
    [SerializeField] private PlayerController player;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private float spawnInterval = 3.5f;
    [SerializeField] private float screenMargin = 1f;

    private List<Pickup> activePickups;
    private float timer;
    private Camera mainCamera;

    private void Start()
    {
        activePickups = new List<Pickup>();
        timer = spawnInterval;
        mainCamera = Camera.main;
    }

    private void Update()
    {
        AnimatePickups();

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

    // One loop, one call: HealthPack and Mine pulse, ScoreOrb pulses AND spins
    private void AnimatePickups()
    {
        // Go backwards, so removing an item doesn't skip the next one
        for (int i = activePickups.Count - 1; i >= 0; i--)
        {
            if (activePickups[i] == null)   // destroyed: picked up or timed out
            {
                activePickups.RemoveAt(i);
            }
            else
            {
                activePickups[i].Animate();
            }
        }
    }

    private void SpawnPickup()
    {
        if (pickupPrefabs == null || pickupPrefabs.Length == 0 || mainCamera == null)
        {
            return;
        }

        float halfHeight = mainCamera.orthographicSize - screenMargin;
        float halfWidth = mainCamera.orthographicSize * mainCamera.aspect - screenMargin;
        Vector2 center = mainCamera.transform.position;

        Vector2 position = center + new Vector2(
            Random.Range(-halfWidth, halfWidth),
            Random.Range(-halfHeight, halfHeight));

        // Pick a random kind. The variable type is Pickup, whatever the child is.
        Pickup prefab = pickupPrefabs[Random.Range(0, pickupPrefabs.Length)];
        Pickup pickup = Instantiate(prefab, position, Quaternion.identity);
        pickup.Init(gameManager);
        activePickups.Add(pickup);
    }
}
