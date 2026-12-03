using System.Collections.Generic;
using UnityEngine;

public class FallingObject : MonoBehaviour
{
    // Balls pass through each other, so one ball can't knock another off course.
    static readonly List<Collider2D> allBalls = new List<Collider2D>();

    // Balls are only visible near the top of the screen. Once a ball drops below this
    // height it turns invisible, and the player has to dodge by intuition.
    // (The camera shows y = -5 to 5; the player stands at about y = -3.6.)
    [SerializeField] float invisibleBelowY = 2f;

    // How strongly gravity pulls the balls: 1 = normal, lower = slower fall.
    [SerializeField] float gravityScale = 0.5f;

    Collider2D col;
    Rigidbody2D rb;
    Renderer rend;
    bool isStuck;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        rend = GetComponent<Renderer>();
        rb.gravityScale = gravityScale;

        allBalls.RemoveAll(c => c == null);
        foreach (Collider2D other in allBalls) Physics2D.IgnoreCollision(col, other);
        allBalls.Add(col);
    }

    void OnDestroy()
    {
        allBalls.Remove(col);
    }

    void Update()
    {
        if (!isStuck && rend.enabled && transform.position.y < invisibleBelowY)
        {
            rend.enabled = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isStuck) return;

        // Hit the player: stick to them and show up again, so you see what got you.
        Rigidbody2D hitBody = collision.rigidbody;
        if (hitBody != null && hitBody.GetComponent<PlayerController>() != null)
        {
            StickTo(hitBody.transform);
            return;
        }
        Destroy(this.gameObject);
    }

    void StickTo(Transform player)
    {
        isStuck = true;
        rend.enabled = true;
        rb.linearVelocity = Vector2.zero;
        Destroy(rb);
        rb = null;
        transform.SetParent(player, true);
    }
}
