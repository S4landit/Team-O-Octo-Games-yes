using System.Drawing;
using UnityEngine;
using UnityEngine.UI;

public class bolognashooter : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private Rigidbody2D rb;
    [SerializeField] private GameObject bologna;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveinput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveinput * speed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Space)) {
            Instantiate(bologna, new Vector3(transform.position.x, transform.position.y, 0), new Quaternion(0, 0, 0, 0));

        }
    }
}
