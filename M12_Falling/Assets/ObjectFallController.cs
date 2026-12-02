using System.Collections;
using UnityEngine;

// Runs the whole flow of the game:
//   1. Opening ambush: a wall of balls reaches the player in exactly 2s (no escape, no death),
//      then a 3s pause.
//   2. Normal play: random balls fall, and they fall more often every 5 seconds.
//   3. Every 6-10s of normal play, a surprise ambush: another wall, then a 1-3s pause.
// While an ambush is running (falling + the pause after it), balls can't kill the player.
public class ObjectFallController : MonoBehaviour
{
    public GameObject fallingObject;

    // True from the moment an ambush wall appears until its pause is over.
    public static bool IsAmbush { get; private set; }

    [Header("Ambush wall")]
    [SerializeField] float ambushFallTime = 2f;      // seconds for the first row to reach the player
    [SerializeField] float ambushGap = 0.5f;         // space between balls; must be narrower than the player
    [SerializeField] int minAmbushRows = 3;
    [SerializeField] int maxAmbushRows = 5;
    [SerializeField] float openingWaitAfterHit = 3f; // pause after the opening ambush hits

    [Header("Random ambushes")]
    [SerializeField] float minTimeBetweenAmbushes = 6f;
    [SerializeField] float maxTimeBetweenAmbushes = 10f;
    [SerializeField] float minWaitAfterAmbush = 1f;
    [SerializeField] float maxWaitAfterAmbush = 3f;

    [Header("Difficulty")]
    [SerializeField] float startSpawnInterval = 0.5f;  // seconds between balls at the start
    [SerializeField] float minSpawnInterval = 0.08f;   // fastest it can ever get
    [SerializeField] float difficultyStep = 5f;        // seconds between difficulty increases
    [SerializeField] float intervalMultiplier = 0.85f; // each increase: interval x 0.85 (more balls)

    Collider2D playerCollider;

    void Awake()
    {
        // The game opens with an ambush. Static values survive a Retry, so reset it here.
        IsAmbush = true;
    }

    void Start()
    {
        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null)
        {
            playerCollider = player.GetComponent<Collider2D>();
        }
        StartCoroutine(RunGame());
    }

    IEnumerator RunGame()
    {
        yield return Ambush(openingWaitAfterHit);

        float spawnInterval = startSpawnInterval;
        float untilSpawn = 0f;
        float untilHarder = difficultyStep;
        float untilAmbush = Random.Range(minTimeBetweenAmbushes, maxTimeBetweenAmbushes);

        while (true)
        {
            float dt = Time.deltaTime;
            untilSpawn -= dt;
            untilHarder -= dt;
            untilAmbush -= dt;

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

            if (untilAmbush <= 0f)
            {
                // Normal spawning and the difficulty clock pause while the ambush runs.
                yield return Ambush(Random.Range(minWaitAfterAmbush, maxWaitAfterAmbush));
                untilAmbush = Random.Range(minTimeBetweenAmbushes, maxTimeBetweenAmbushes);
            }

            yield return null;
        }
    }

    IEnumerator Ambush(float waitAfterHit)
    {
        IsAmbush = true;
        float timeUntilLastRowHits = SpawnAmbushWall();
        yield return new WaitForSeconds(timeUntilLastRowHits);
        yield return new WaitForSeconds(waitAfterHit);
        FallingObject.ClearStuckBalls(); // the pile on the player disappears as normal play resumes
        IsAmbush = false;
    }

    void SpawnRandomBall()
    {
        Instantiate(fallingObject, new Vector3(Random.Range(-10, 10), 10, 0), Quaternion.identity);
    }

    // 3-5 rows of balls stacked above the screen, each row spaced so the player can't
    // fit between its balls. The block falls together at one steady speed: the first
    // row lands on the player after ambushFallTime, the rows behind it land right after.
    // Returns how many seconds until the last row hits.
    float SpawnAmbushWall()
    {
        Camera cam = Camera.main;
        float radius = fallingObject.GetComponent<CircleCollider2D>().radius
                     * fallingObject.transform.localScale.x;
        float diameter = 2f * radius;
        float spacing = diameter + ambushGap;

        // Cover the whole screen and the whole platform, whichever is wider.
        float halfWidth = Mathf.Max(cam.orthographicSize * cam.aspect, 10f) + diameter;
        float centerX = cam.transform.position.x;
        float firstRowY = cam.transform.position.y + cam.orthographicSize + diameter;

        // Speed the block needs so the first row lands in exactly ambushFallTime.
        float playerTop = playerCollider != null ? playerCollider.bounds.max.y : -3f;
        float speed = (firstRowY - radius - playerTop) / ambushFallTime;
        float rowDelay = spacing / speed; // time between one row landing and the next

        int rows = Random.Range(minAmbushRows, maxAmbushRows + 1);
        for (int row = 0; row < rows; row++)
        {
            float y = firstRowY + row * spacing;
            float arriveAt = Time.time + ambushFallTime + row * rowDelay;
            float offset = (row % 2 == 1) ? spacing / 2f : 0f; // stagger rows like a brick wall

            for (float x = centerX - halfWidth + offset; x <= centerX + halfWidth; x += spacing)
            {
                GameObject ball = Instantiate(fallingObject, new Vector3(x, y, 0), Quaternion.identity);
                ball.GetComponent<FallingObject>().MakeAmbushBall(playerCollider, arriveAt);
            }
        }

        return ambushFallTime + (rows - 1) * rowDelay;
    }
}
