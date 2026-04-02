using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BallCurve : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Speed Settings")]
    [SerializeField] private float startSpeed = 8f;
    [SerializeField] private float speedIncreasePerHit = 0.5f;
    [SerializeField] private float maxSpeed = 18f;

    [Header("Curve Settings")]
    [SerializeField] private float maxBounceAngle = 75f;
    

    private float currentSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        currentSpeed = startSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Paddle"))
            return;

        ApplyCurveBounce(collision);
    }

    private void ApplyCurveBounce(Collision2D collision)
    {
       
        currentSpeed += speedIncreasePerHit;
        currentSpeed = Mathf.Clamp(currentSpeed, startSpeed, maxSpeed);

       
        float paddleCenterY = collision.transform.position.y;

        
        float ballY = transform.position.y;

        
        float difference = ballY - paddleCenterY;

        
        float paddleHeight = collision.collider.bounds.size.y;

        
        float normalizedHit = difference / (paddleHeight / 2f);
        normalizedHit = Mathf.Clamp(normalizedHit, -1f, 1f);

        
        float bounceAngle = normalizedHit * maxBounceAngle;

        
        float horizontalDirection = Mathf.Sign(transform.position.x - collision.transform.position.x);

        
        Vector2 newDirection = new Vector2(
            horizontalDirection,
            Mathf.Sin(bounceAngle * Mathf.Deg2Rad)
        ).normalized;

        
        rb.linearVelocity = newDirection * currentSpeed;
    }

    
    public void ResetSpeed()
    {
        currentSpeed = startSpeed;
    }
}
