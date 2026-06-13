using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] fruitPrefabs;    
    public GameObject bombPrefab;

    [Header("Configuracion por nivel")]
    public float[] spawnIntervals = { 2.0f, 1.2f, 0.6f };
    
    // Incrementamos los valores por defecto para que suban un poco más alto
    // Originales eran: { 5f, 7f, 9f } -> Nuevos: { 7.5f, 9.5f, 11.5f }
    public float[] launchForces = { 7.5f, 9.5f, 11.5f }; 
    public float[] bombChances = { 0f, 0.2f, 0.35f };

    [Header("Ajuste de Altura Global")]
    [Tooltip("Multiplicador opcional para elevar o bajar la altura de todas las frutas a la vez.")]
    public float heightMultiplier = 2.0f;

    private float timer;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.lives <= 0) return;

        timer += Time.deltaTime;
        int level = GetCurrentLevelIndex();
        float interval = spawnIntervals[level];

        if (timer >= interval)
        {
            timer = 0f;
            SpawnObject(level);
        }
    }

    int GetCurrentLevelIndex()
    {
        if (GameManager.Instance == null) return 0;
        return Mathf.Clamp(GameManager.Instance.currentLevel - 1, 0, 2);
    }

    void SpawnObject(int level)
    {
        Vector3 spawnPos = new Vector3(
            Random.Range(-1.2f, 1.2f),
            0.0f,
            Random.Range(1.5f, 2.5f)
        );

        bool spawnBomb = Random.value < bombChances[level];
        GameObject prefab;

        if (spawnBomb)
        {
            prefab = bombPrefab;
        }
        else
        {
            if (fruitPrefabs.Length == 0) return;
            int randomIndex = Random.Range(0, fruitPrefabs.Length);
            prefab = fruitPrefabs[randomIndex];
        }

        if (prefab == null) return;

        GameObject obj = Instantiate(prefab, spawnPos, Random.rotation);
        Rigidbody rb = obj.GetComponent<Rigidbody>();

        if (rb != null)
        {
            // Aplicamos la fuerza base del nivel multiplicada por nuestro modificador global
            float appliedForce = launchForces[level] * heightMultiplier;

            Vector3 initialVelocity = new Vector3(
                Random.Range(-0.5f, 0.5f),
                appliedForce, // Fuerza vertical modificada
                Random.Range(-0.2f, 0.2f)
            );

            rb.velocity = initialVelocity;
            rb.angularVelocity = Random.insideUnitSphere * 3f;
        }

        // Subimos el tiempo de vida de 4 a 5 segundos, ya que al subir más alto 
        // la fruta tardará un poco más en completar su parábola de caída.
        Destroy(obj, 5.0f); 
    }
}