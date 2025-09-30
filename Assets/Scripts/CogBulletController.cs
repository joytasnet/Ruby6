using UnityEngine;

public class CogBulletController : MonoBehaviour
{
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        
    }
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    // Update is called once per frame
    public void Launch(Vector2 direction, float force)
    {
        rb.AddForce(direction * force, ForceMode2D.Impulse);
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        //Debug.Log("Cogbullet collision with " + other.gameObject);
        EnemyController enemyCon = other.collider.GetComponent<EnemyController>();
        if (enemyCon != null)
        {
            enemyCon.Fix();
        }
        Destroy(gameObject);
    }
}
