using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(Collider2D))]
public class FallingPlatform2D : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float fallDelay = 1.5f;
    [SerializeField] private float blinkTime = 0.5f;
    [SerializeField] private float blinkInterval = 0.1f;
    [SerializeField] private float fallDuration = 2f;
    [SerializeField] private float respawnDelay = 3f;

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color warningColor = Color.red;
    [SerializeField] private Color fallenColor = Color.gray;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Collider2D col;

    private Coroutine routine;
    private Vector3 startPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        startPosition = transform.position;
        SetStaticState();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (routine != null) return;
        if (!collision.collider.CompareTag("Player")) return;

        routine = StartCoroutine(PlatformRoutine());
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (routine == null) return;
        if (!collision.collider.CompareTag("Player")) return;

        StopCoroutine(routine);
        routine = null;
        sr.color = normalColor;
    }

    private IEnumerator PlatformRoutine()
    {
        yield return new WaitForSeconds(fallDelay - blinkTime);
        yield return Blink();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f;
        sr.color = fallenColor;

        yield return new WaitForSeconds(fallDuration);

        rb.simulated = false;
        col.enabled = false;
        sr.enabled = false;

        yield return new WaitForSeconds(respawnDelay);

        Respawn();
    }

    private IEnumerator Blink()
    {
        float time = 0f;
        bool state = false;

        while (time < blinkTime)
        {
            sr.color = state ? warningColor : normalColor;
            state = !state;

            time += blinkInterval;
            yield return new WaitForSeconds(blinkInterval);
        }
    }

    private void Respawn()
    {
        transform.position = startPosition;

        rb.simulated = true;
        SetStaticState();

        col.enabled = true;
        sr.enabled = true;
        sr.color = normalColor;

        routine = null;
    }

    private void SetStaticState()
    {
        rb.bodyType = RigidbodyType2D.Static;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }
}
