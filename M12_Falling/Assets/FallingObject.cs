using System.Collections.Generic;
using UnityEngine;

public class FallingObject : MonoBehaviour
{
    // Normal balls pass through every other ball, so a stray ball can never knock a
    // hole in an ambush wall. Ambush balls do collide with each other, so they can
    // pile up on top of one another.
    static readonly List<Collider2D> normalBalls = new List<Collider2D>();
    static readonly List<Collider2D> ambushBalls = new List<Collider2D>();

    // Ambush balls currently stuck on the player; cleared when the ambush ends.
    static readonly List<GameObject> stuckBalls = new List<GameObject>();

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

        // Every ball starts out as a normal ball that ignores all other balls.
        normalBalls.RemoveAll(c => c == null);
        ambushBalls.RemoveAll(c => c == null);
        foreach (Collider2D other in normalBalls) Physics2D.IgnoreCollision(col, other);
        foreach (Collider2D other in ambushBalls) Physics2D.IgnoreCollision(col, other);
        normalBalls.Add(col);
    }

    void OnDestroy()
    {
        normalBalls.Remove(col);
        ambushBalls.Remove(col);
        stuckBalls.Remove(gameObject);
    }

    // Turns this ball into part of an ambush wall: no gravity, it glides down at
    // whatever speed makes it touch the target's top exactly at arriveAt.
    public void MakeAmbushBall(Collider2D target, float arriveAt)
    {
        // Collide with other ambush balls so they can stack on the player.
        normalBalls.Remove(col);
        foreach (Collider2D other in ambushBalls)
        {
            if (other != null) Physics2D.IgnoreCollision(col, other, false);
        }
        ambushBalls.Add(col);

        isAmbushBall = true;
        rb.mass = 0.01f; // light, so landing on the player doesn't shove them
        if (target == null) return; // player already gone: just fall with gravity
        ambushTarget = target;
        this.arriveAt = arriveAt;
        rb.gravityScale = 0f;
    }

    // Removes the pile of ambush balls from the player. Called when an ambush ends.
    public static void ClearStuckBalls()
    {
        foreach (GameObject ball in stuckBalls.ToArray())
        {
            if (ball != null) Destroy(ball);
        }
        stuckBalls.Clear();
    }

    void FixedUpdate()
    {
        if (!isAmbushBall || rb == null || ambushTarget == null) return;

        float remaining = arriveAt - Time.time;
        if (remaining <= Time.fixedDeltaTime) return; // last step: keep the current speed

        // Re-aimed every physics step, so it still arrives on time even if the
        // player is still dropping onto the platform when the wall appears.
        float distance = col.bounds.min.y - ambushTarget.bounds.max.y;
        rb.linearVelocity = new Vector2(0f, -distance / remaining);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isAmbushBall && rb != null)
        {
            // Hit the player, or a ball already stuck to the player? Stick on.
            Rigidbody2D hitBody = collision.rigidbody;
            if (hitBody != null && hitBody.GetComponent<PlayerController>() != null)
            {
                StickTo(hitBody.transform);
                return;
            }
        }
        Destroy(this.gameObject);
    }

    // Becomes part of the player: rides along with them, and other ambush balls
    // can land on it to build up the pile.
    void StickTo(Transform player)
    {
        rb.linearVelocity = Vector2.zero;
        Destroy(rb);
        rb = null;
        transform.SetParent(player, true);
        stuckBalls.Add(gameObject);
    }
}
