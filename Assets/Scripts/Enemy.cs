
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemySpawner spawner;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();

        if (health == null)
            return;

        if (!health.TryTakeDamage())
            return;

        Debug.Log("PLAYER HIT!");

        if (health.lives > 0 && spawner != null)
        {
            spawner.RestartWave();
            health.AllowDamage();
        }
    }
}
