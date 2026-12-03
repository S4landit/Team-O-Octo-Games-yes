using UnityEngine;

public class bollet : MonoBehaviour
{
    private BoxCollider2D collider;
    [SerializeField] private float bulletspeed = 12f;
    void Start() { 
        collider = GetComponent<BoxCollider2D>();
    }
    void Update()
    {
        transform.position += new Vector3(0, Time.deltaTime * bulletspeed, 0);

        if (transform.position.y > 6.25) {
            Destroy(gameObject);
        }
    }
}
