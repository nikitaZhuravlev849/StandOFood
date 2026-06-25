using System.Collections.Generic;
using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    public static FoodSpawner Instance { get; private set; }

    [Header("Spawn Points")]
    public Transform plateSpawnPoint;
    public Transform burgerSpawnPoint;
    public Transform coffeeSpawnPoint;
    public Transform cookieSpawnPoint;

    [Header("Burger Prefabs (0=Burger1 .. 4=Burger5)")]
    public GameObject[] burgerPrefabs;

    [Header("Plate Prefabs (0=Red, 1=Black, 2=White)")]
    public GameObject[] platePrefabs;

    [Header("Extras")]
    public GameObject coffeePrefab;
    public GameObject cookiePrefab;

    private readonly List<GameObject> spawnedObjects = new List<GameObject>();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void SpawnForOrder(OrderData order)
    {
        ClearSpawned();

        if (platePrefabs  != null && (int)order.plate  < platePrefabs.Length)
            Spawn(platePrefabs[(int)order.plate],   plateSpawnPoint,  FoodCategory.Plate);

        if (burgerPrefabs != null && (int)order.burger < burgerPrefabs.Length)
            Spawn(burgerPrefabs[(int)order.burger], burgerSpawnPoint, FoodCategory.Burger);

        if (order.extra == ExtraType.Coffee && coffeePrefab != null)
            Spawn(coffeePrefab, coffeeSpawnPoint, FoodCategory.Extra);
        else if (order.extra == ExtraType.Cookie && cookiePrefab != null)
            Spawn(cookiePrefab, cookieSpawnPoint, FoodCategory.Extra);
    }

    void Spawn(GameObject prefab, Transform point, FoodCategory cat)
    {
        if (prefab == null || point == null) return;
        var go = Instantiate(prefab, point.position, point.rotation);
        var fi = go.GetComponent<FoodItem>() ?? go.AddComponent<FoodItem>();
        fi.category = cat;
        spawnedObjects.Add(go);
    }

    public void RemoveFood(GameObject food) => spawnedObjects.Remove(food);

    public void ClearSpawned()
    {
        foreach (var go in spawnedObjects)
            if (go != null) Destroy(go);
        spawnedObjects.Clear();
    }
}
