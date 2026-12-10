using UnityEngine;

// Spawns triangles just outside the edges of the screen.
// The time between spawns gets shorter, so the game gets harder.

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private PlayerController player;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private float startInterval = 1.5f;
    [SerializeField] private float minimumInterval = 0.4f;
    [SerializeField] private float intervalDecrease = 0.03f;
    [SerializeField] private float edgeOffset = 1f;

    private float currentInterval;
    private float timer;
    private Camera mainCamera;

    public float CurrentInterval
    {
        get { return currentInterval; }
        private set
        {
            if (value < minimumInterval)
            {
                currentInterval = minimumInterval;
            }
            else
            {
                currentInterval = value;
            }
        }
    }

    private void Start()
    {
        CurrentInterval = startInterval;
        timer = startInterval;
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
            SpawnEnemy();
            CurrentInterval = CurrentInterval - intervalDecrease;
            timer = CurrentInterval;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null || mainCamera == null)
        {
            return;
        }

        Enemy enemy = Instantiate(enemyPrefab, GetEdgePosition(), Quaternion.identity);
        enemy.Init(player, gameManager);
    }

    // A random point just outside one of the 4 screen edges
    private Vector2 GetEdgePosition()
    {
        float halfHeight = mainCamera.orthographicSize + edgeOffset;
        float halfWidth = mainCamera.orthographicSize * mainCamera.aspect + edgeOffset;
        Vector2 center = mainCamera.transform.position;

        int side = Random.Range(0, 4);
        float x;
        float y;

        if (side == 0) // top
        {
            x = Random.Range(-halfWidth, halfWidth);
            y = halfHeight;
        }
        else if (side == 1) // bottom
        {
            x = Random.Range(-halfWidth, halfWidth);
            y = -halfHeight;
        }
        else if (side == 2) // left
        {
            x = -halfWidth;
            y = Random.Range(-halfHeight, halfHeight);
        }
        else // right
        {
            x = halfWidth;
            y = Random.Range(-halfHeight, halfHeight);
        }

        return center + new Vector2(x, y);
    }
}
