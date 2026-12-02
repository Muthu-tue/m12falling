using System.Collections.Generic;
using UnityEngine;

public class FallingObject : MonoBehaviour
{
    // Every ball currently in the scene. Balls pass through each other, so a stray
    // ball can never knock a hole in an ambush wall.
    static readonly List<Collider2D> liveBalls = new List<Collider2D>();

    Collider2D col;
    Rigidbody2D rb;

    // Only used by ambush balls: what they fall onto and the moment they must arrive.
    bool isAmbushBall;
    Collider2D ambushTarget;
    float arriveAt;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        liveBalls.RemoveAll(c => c == null);
        foreach (Collider2D other in liveBalls)
        {
            Physics2D.IgnoreCollision(col, other);
        }
        liveBalls.Add(col);
    }

    void OnDestroy()
    {
        liveBalls.Remove(col);
    }

    // Turns this ball into part of an ambush wall: no gravity, it glides down at
    // whatever speed makes it touch the target's top exactly at arriveAt.
    public void MakeAmbushBall(Collider2D target, float arriveAt)
    {
        if (target == null) return; // player already gone: just fall normally
        isAmbushBall = true;
        ambushTarget = target;
        this.arriveAt = arriveAt;
        rb.gravityScale = 0f;
    }

    void FixedUpdate()
    {
        if (!isAmbushBall || ambushTarget == null) return;

        float remaining = arriveAt - Time.time;
        if (remaining <= Time.fixedDeltaTime) return; // last step: keep the current speed

        // Re-aimed every physics step, so it still arrives on time even if the
        // player is still dropping onto the platform when the wall appears.
        float distance = col.bounds.min.y - ambushTarget.bounds.max.y;
        rb.linearVelocity = new Vector2(0f, -distance / remaining);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(this.gameObject);
    }
}
