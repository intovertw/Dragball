using Unity.VisualScripting;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    [SerializeField] private GameObject gameOverGroup;
    private Rigidbody2D rb;

    private Vector2 dragDistance;
    private bool isMoved;
    private bool isFrozen;
    private bool winState;

    [Header("Win Group")]
    [SerializeField] private GameObject winGroup;

    [Header("Guideline")]
    coords startPointX = new coords(0,0);
    coords endPointX = new coords(0,0);

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        winState = false;
        isMoved = false;
        isFrozen = false;

        coords.DrawLine(startPointX, endPointX, 0.1f, Color.white);
        coords.line.SetActive(false);
    }

    private void Update()
    {
        startPointX = new coords(transform.position.x, transform.position.y);
        endPointX = new coords(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y);

        coords.UpdateLine(startPointX, endPointX);

        if (isMoved && !isFrozen)
        {
            rb.constraints = ~RigidbodyConstraints2D.FreezeAll;
        }
    }

    private void OnMouseDrag()
    {
        dragDistance = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);

        coords.line.SetActive(true);
    }

    private void OnMouseUp()
    {
        rb.angularVelocity = 0;
        rb.AddForce(dragDistance * 1000);

        if (!isMoved)
        {
            isMoved = true;
        }
        if (isFrozen)
        {
            isFrozen = false;
        }

        coords.line.SetActive(false);
    }

    private void OnBecameInvisible()
    {
        if (!winState)
        {
            gameOverGroup.SetActive(true);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Doink: " + collision.gameObject.tag);
        if (collision.gameObject.tag == "Win")
        {
            winState = true;
            winGroup.SetActive(true);
        }
        if (collision.gameObject.tag == "Death")
        {
            if (!winState)
            {
                gameOverGroup.SetActive(true);
            }
            
            Destroy(gameObject);
        }
        if (collision.gameObject.tag == "Sticky")
        {
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
            isFrozen = true;
        }
    }
}
