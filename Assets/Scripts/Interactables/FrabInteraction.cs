
using UnityEngine;
using EventSystems;

public class FrabInteraction : MonoBehaviour
{
    public Transform stopPoint;
    private bool isMoving = false;
    private bool isTalking = false;
    public float moveSpeed = 2f;
    public int messageNumber = 1;
    public bool isTutorial = true;
    private bool sentMessage = false;
    private Rigidbody2D rb;
    Animator animator;
    public bool reachedPoint = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        if (isMoving && stopPoint != null)
        {
            Vector2 newPos = Vector2.MoveTowards(rb.position,
                 stopPoint.position, moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);

            if (Vector2.Distance(rb.position, stopPoint.position) < 0.5f)
            {
                isMoving = false;
                animator.SetBool("IsRunning", false);
                GameEventSystem.ShowMessage(messageNumber);
                sentMessage = true;
                reachedPoint = true;
            }
        }
        else if (isTalking)
        {
            isTalking = false;
            GameEventSystem.ShowMessage(messageNumber);
            sentMessage = true;
        }
    }


    public void StartMove()
    {
        isMoving = true;
        animator.SetBool("IsRunning", true);
    }
    public void StartTalking()
    {
        isTalking = true;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Physics2D.IgnoreCollision(collision.collider, GetComponent<Collider2D>());
        }
    }

    void OnBecameInvisible()
    {
        if (isTutorial && sentMessage)
        {
            gameObject.SetActive(false);
        }
    }
}
