using UnityEngine;

public class Bullet : MonoBehaviour
{
    void Update()
    {
        if (transform.position.y > 10f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            ScoreManager.Instance.AddScore(100);

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
