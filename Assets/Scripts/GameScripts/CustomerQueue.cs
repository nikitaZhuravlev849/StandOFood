using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CustomerQueue : MonoBehaviour
{
    public static CustomerQueue Instance { get; private set; }

    [Header("Customer Prefabs")]
    public List<GameObject> customerPrefabs;

    [Header("Queue Layout")]
    public Transform       spawnPoint;
    public List<Transform> queuePositions;

    [Header("Settings")]
    public float spawnInterval    = 12f;
    public float customerPatience = 40f;
    public int   maxCustomers     = 4;

    [Header("Serve Button")]
    public Button serveButton;

    public CustomerAI FirstInQueue => queue.Count > 0 ? queue[0] : null;

    private readonly List<CustomerAI> queue = new List<CustomerAI>();
    private float timer;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (serveButton != null) serveButton.gameObject.SetActive(false);
        SpawnCustomer();
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
        timer += Time.deltaTime;
        if (timer >= spawnInterval) { timer = 0f; SpawnCustomer(); }
    }

    void SpawnCustomer()
    {
        if (queue.Count >= maxCustomers) return;
        if (customerPrefabs == null || customerPrefabs.Count == 0) return;

        var prefab = customerPrefabs[UnityEngine.Random.Range(0, customerPrefabs.Count)];
        var go     = Instantiate(prefab, spawnPoint.position, Quaternion.identity);

        var ai = go.GetComponent<CustomerAI>() ?? go.AddComponent<CustomerAI>();
        ai.Init(OrderData.Random(), customerPatience);
        ai.OnServed += OnCustomerDone;
        ai.OnLeft   += OnCustomerDone;

        int idx = queue.Count;
        queue.Add(ai);

        ai.WalkTo(GetQueuePos(idx), idx == 0 ? (Action)OnFirstArrived : null);
    }

    void OnFirstArrived()
    {
        if (queue.Count == 0) return;
        queue[0].ShowOrderBubble();
        queue[0].StartPatience();
        FoodSpawner.Instance?.SpawnForOrder(queue[0].Order);
        UpdateServeButton();
    }

    void OnCustomerDone(CustomerAI ai)
    {
        ai.OnServed -= OnCustomerDone;
        ai.OnLeft   -= OnCustomerDone;
        queue.Remove(ai);

        for (int i = 0; i < queue.Count; i++)
        {
            int captured = i;
            queue[i].WalkTo(GetQueuePos(i), i == 0 ? (Action)OnFirstArrived : null);
        }

        TraySystem.Instance?.Clear();
        FoodSpawner.Instance?.ClearSpawned();
        UpdateServeButton();

        StartCoroutine(DelayedSpawn());
    }

    IEnumerator DelayedSpawn()
    {
        yield return new WaitForSeconds(2f);
        SpawnCustomer();
    }

    public void UpdateServeButton()
    {
        if (serveButton == null) return;
        bool ready = TraySystem.Instance != null
                  && TraySystem.Instance.IsComplete
                  && FirstInQueue != null;
        serveButton.gameObject.SetActive(ready);
    }

    Vector3 GetQueuePos(int idx) =>
        queuePositions[Mathf.Min(idx, queuePositions.Count - 1)].position;
}
