using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

// Propósito: Gestiona una emboscada por oleadas mediante corrutinas para desbloquear la recompensa final. | Autor: Saskia
[RequireComponent(typeof(Collider2D))]
public sealed class WaveEncounterZone : MonoBehaviour
{
    [SerializeField] private EnemyBase waveEnemyPrefab;
    [SerializeField] private List<Transform> spawnPoints = new List<Transform>();
    [SerializeField] private int totalWaves = 2;
    [SerializeField] private int enemiesPerWave = 2;
    [SerializeField] private float delayBetweenWaves = 1.5f;
    [SerializeField] private SealedBarrier arenaBarrier;
    [SerializeField] private GameObject rewardObject;
    [SerializeField] private TMP_Text statusText;

    private readonly List<EnemyBase> activeEnemies = new List<EnemyBase>();
    private bool started;
    private bool completed;

    public int TotalWaves
    {
        get => totalWaves;
        set => totalWaves = Mathf.Clamp(value, 1, 5);
    }

    public int EnemiesPerWave
    {
        get => enemiesPerWave;
        set => enemiesPerWave = Mathf.Clamp(value, 1, 6);
    }

    public float DelayBetweenWaves
    {
        get => delayBetweenWaves;
        set => delayBetweenWaves = Mathf.Clamp(value, 0.5f, 5f);
    }

    public bool IsCompleted => completed;

    private void Awake()
    {
        TotalWaves = totalWaves;
        EnemiesPerWave = enemiesPerWave;
        DelayBetweenWaves = delayBetweenWaves;

        if (rewardObject)
            rewardObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (started || completed)
            return;

        if (!other.TryGetComponent(out PlayerVitals player) || player.Health <= 0)
            return;

        started = true;
        StartCoroutine(SpawnWavesRoutine(player.transform));
    }

    private IEnumerator SpawnWavesRoutine(Transform playerTransform)
    {
        if (arenaBarrier)
            arenaBarrier.ForceClose();

        for (int waveIndex = 1; waveIndex <= TotalWaves; waveIndex++)
        {
            UpdateStatus($"Oleada {waveIndex}/{TotalWaves}: derrota a los guardianes");
            SpawnWave(playerTransform);

            // Espera hasta que todos los enemigos activos de la oleada actual hayan sido derrotados.
            while (activeEnemies.Count(enemy => enemy != null && enemy.IsAlive) > 0)
                yield return new WaitForSeconds(0.25f);

            activeEnemies.Clear();
            if (waveIndex < TotalWaves)
                yield return new WaitForSeconds(DelayBetweenWaves);
        }

        completed = true;
        if (arenaBarrier)
            arenaBarrier.ForceOpen();
        if (rewardObject)
            rewardObject.SetActive(true);

        UpdateStatus("Zona asegurada. Recoge la reliquia final.");
    }

    private void SpawnWave(Transform playerTransform)
    {
        if (!waveEnemyPrefab || spawnPoints == null || spawnPoints.Count == 0)
            return;

        for (int index = 0; index < EnemiesPerWave; index++)
        {
            Transform point = spawnPoints[index % spawnPoints.Count];
            if (!point)
                continue;

            EnemyBase spawned = Instantiate(waveEnemyPrefab, point.position, Quaternion.identity);
            spawned.AssignTarget(playerTransform);
            activeEnemies.Add(spawned);
        }
    }

    private void UpdateStatus(string message)
    {
        if (statusText)
            statusText.text = message;
    }
}
