using UnityEngine;
using TMPro;

public class GameHUD : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI timeText;

    void Start()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnMoneyChanged += OnMoney;
        GameManager.Instance.OnTimeChanged  += OnTime;
        OnMoney(0f);
        OnTime(GameManager.Instance.TimeLeft);
    }

    void OnDestroy()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnMoneyChanged -= OnMoney;
        GameManager.Instance.OnTimeChanged  -= OnTime;
    }

    void OnMoney(float m) => moneyText.text = $"${m:F0}";

    void OnTime(float t)
    {
        int m = Mathf.FloorToInt(t / 60f);
        int s = Mathf.FloorToInt(t % 60f);
        timeText.text = $"{m:00}:{s:00}";
    }
}
