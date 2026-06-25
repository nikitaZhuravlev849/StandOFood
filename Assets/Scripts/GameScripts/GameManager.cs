using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Level")]
    public float levelDuration = 180f;
    public float targetMoney   = 100f;

    public float Money    { get; private set; }
    public float TimeLeft { get; private set; }
    public bool  IsPlaying { get; private set; }

    public event Action<float> OnMoneyChanged;
    public event Action<float> OnTimeChanged;
    public event Action        OnGameOver;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        TimeLeft  = levelDuration;
        IsPlaying = true;
    }

    void Update()
    {
        if (!IsPlaying) return;
        TimeLeft -= Time.deltaTime;
        OnTimeChanged?.Invoke(TimeLeft);
        if (TimeLeft <= 0f) EndGame();
    }

    public void AddMoney(float amount)
    {
        Money += amount;
        OnMoneyChanged?.Invoke(Money);
    }

    void EndGame()
    {
        IsPlaying = false;
        OnGameOver?.Invoke();
        Debug.Log($"[GameManager] Игра окончена! Заработано: ${Money:F0}");
    }
}
