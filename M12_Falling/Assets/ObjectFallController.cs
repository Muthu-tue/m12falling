using UnityEngine;

// Spawns balls at random spots above the screen. Every few seconds the game gets
// harder: balls start falling more often.
public class ObjectFallController : MonoBehaviour
{
    public GameObject fallingObject;

    [Header("Difficulty")]
    [SerializeField] float startSpawnInterval = 0.3f;  // seconds between balls at the start
    [SerializeField] float minSpawnInterval = 0.05f;   // fastest it can ever get
    [SerializeField] float difficultyStep = 5f;        // seconds between difficulty increases
    [SerializeField] float intervalMultiplier = 0.85f; // each increase: interval x 0.85 (more balls)

    float spawnInterval;
    float untilSpawn;
    float untilHarder;

    void Start()
    {
        spawnInterval = startSpawnInterval;
        untilSpawn = 0f;
        untilHarder = difficultyStep;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        untilSpawn -= dt;
        untilHarder -= dt;

        while (untilSpawn <= 0f)
        {
            SpawnRandomBall();
            untilSpawn += spawnInterval;
        }

        if (untilHarder <= 0f)
        {
            spawnInterval = Mathf.Max(minSpawnInterval, spawnInterval * intervalMultiplier);
            untilHarder += difficultyStep;
        }
    }

    void SpawnRandomBall()
    {
        Instantiate(fallingObject, new Vector3(Random.Range(-10, 10), 10, 0), Quaternion.identity);
    }
}
