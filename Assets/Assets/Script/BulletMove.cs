using UnityEngine;

public class BulletMove : MonoBehaviour
{
    public float speed = 10f;
    public float damage = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enermy"))
        {
            EnermyHP enermy = collision.GetComponent<EnermyHP>();
            if (enermy != null)
            {
                enermy.TakeDamage(damage);
            }

            Destroy(gameObject);
        }
    }
}
