using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class PlayerMovement : MonoBehaviour
{
    //public Transform cameraTransform;

    private float horizontal;
    public float speed;
    public bool canmove;
    public bool faceingRight = true;
    public Animator animate;

    [SerializeField] private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        canmove = true;
    }
    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(rb.velocity.x, 0);
        Flip();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        /*float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector2 direction = new Vector2(x, y).normalized;
        Move(direction);
        animate.SetFloat("Speed", Mathf.Abs(x));

        if (x > 0 && !faceingRight)
        {
            Flip();
        }
        if (x < 0 && faceingRight)
        {
            Flip();
        }

        if (y > 0 || y < 0)
        {
            animate.SetFloat("Speed", Mathf.Abs(y));
        }*/
        float x = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
        animate.SetFloat("Speed", Mathf.Abs(x));
    }
    void Move(Vector2 direction)
    {
        Vector2 pos = transform.position;
        pos += direction * speed * Time.deltaTime;

        //pos.y = Mathf.Clamp(pos.y, -7.25f, -3.25f);
        //pos.y = Mathf.Clamp(pos.y, -2f, 0f);

        transform.position = pos;
    }

    /*void Flip()
    {
        Vector3 currentScale = gameObject.transform.localScale;
        currentScale.x *= -1;
        gameObject.transform.localScale = currentScale;

        faceingRight = !faceingRight;
    }*/
    private void Flip()
    {
        if (faceingRight && horizontal < 0f || !faceingRight && horizontal > 0f)
        {
            faceingRight = !faceingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
}