using UnityEngine;

public class EvilBullet : MonoBehaviour
{
    [SerializeField] private float bulletspeed = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position -= new Vector3(0, Time.deltaTime * bulletspeed, 0);

        if (transform.position.y < -6.25)
        {
            Destroy(gameObject);
        }
    }
}
