
using UnityEngine;
using TMPro;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public TMP_Text waveText;

    public int rows = 3;
    public int columns = 8;

    public float spacingX = 1.5f;
    public float spacingY = 1.2f;

    public float speed = 2f;
    public float dropDistance = 0.5f;

    public float leftBoundary = -8f;
    public float rightBoundary = 8f;

    private int currentWave = 1;
    private int direction = 1;

    private Transform currentFormation;

    void Start()
    {
        SpawnWave();
    }

    void Update()
    {
        if (currentFormation == null)
            return;

        if (currentFormation.childCount == 0)
        {
            currentWave++;
            SpawnWave();
            return;
        }

        MoveFormation();
    }

    void SpawnWave()
    {
        GameObject formation = new GameObject("Enemy Formation");
        currentFormation = formation.transform;

        direction = 1;

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                Vector3 spawnPosition = new Vector3(
                    -5f + column * spacingX,
                    3f - row * spacingY,
                    0f
                );

                GameObject enemy = Instantiate(
                    enemyPrefab,
                    spawnPosition,
                    Quaternion.identity
                );

                enemy.transform.SetParent(currentFormation, true);

                Enemy enemyScript = enemy.GetComponent<Enemy>();

                if (enemyScript != null)
                {
                    enemyScript.spawner = this;
                }
            }
        }

        speed = 2f + (currentWave - 1) * 0.3f;

        UpdateWaveText();

        Debug.Log("WAVE " + currentWave);
    }

  void UpdateWaveText()
{
    if (waveText == null)
    {
        Debug.LogWarning("Wave Text reference is missing!");
        return;
    }

    waveText.text = "WAVE: " + currentWave;
}


    void MoveFormation()
    {
        SpriteRenderer[] enemies =
            currentFormation.GetComponentsInChildren<SpriteRenderer>();

        if (enemies.Length == 0)
            return;

        float leftEdge = float.MaxValue;
        float rightEdge = float.MinValue;

        foreach (SpriteRenderer enemy in enemies)
        {
            leftEdge = Mathf.Min(leftEdge, enemy.bounds.min.x);
            rightEdge = Mathf.Max(rightEdge, enemy.bounds.max.x);
        }

        if (direction == 1 && rightEdge >= rightBoundary)
        {
            direction = -1;
            currentFormation.position += Vector3.down * dropDistance;
        }
        else if (direction == -1 && leftEdge <= leftBoundary)
        {
            direction = 1;
            currentFormation.position += Vector3.down * dropDistance;
        }

        currentFormation.position +=
            Vector3.right * direction * speed * Time.deltaTime;
    }

    public void RestartWave()
    {
        if (currentFormation == null)
            return;

        Destroy(currentFormation.gameObject);
        currentFormation = null;

        SpawnWave();
    }
}