using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OrderBubbleUI : MonoBehaviour
{
    [Header("Layout")]
    public Transform  iconRoot;
    public GameObject iconPrefab;

    [Header("Patience")]
    public Slider patienceSlider;

    [Header("Sprites")]
    public Sprite[] burgerSprites;
    public Sprite[] plateSprites;
    public Sprite   coffeeSprite;
    public Sprite   cookieSprite;

    private CustomerAI customer;
    private readonly List<GameObject> icons = new List<GameObject>();

    void Awake()
    {
        customer = GetComponentInParent<CustomerAI>();
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (customer == null || patienceSlider == null || customer.PatienceMax <= 0) return;
        float norm = customer.PatienceRemaining / customer.PatienceMax;
        patienceSlider.value = Mathf.Clamp01(norm);

        var fill = patienceSlider.fillRect?.GetComponent<Image>();
        if (fill != null) fill.color = norm < 0.3f ? Color.red : Color.green;
    }

    public void Show(OrderData order)
    {
        gameObject.SetActive(true);
        ClearIcons();
        AddIcon(Sprite(plateSprites,  (int)order.plate));
        AddIcon(Sprite(burgerSprites, (int)order.burger));
        if (order.extra == ExtraType.Coffee) AddIcon(coffeeSprite);
        if (order.extra == ExtraType.Cookie) AddIcon(cookieSprite);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        ClearIcons();
    }

    void AddIcon(Sprite sprite)
    {
        if (iconPrefab == null || iconRoot == null) return;
        var go  = Instantiate(iconPrefab, iconRoot);
        var img = go.GetComponent<Image>();
        if (img != null && sprite != null) img.sprite = sprite;
        icons.Add(go);
    }

    void ClearIcons()
    {
        foreach (var go in icons) if (go != null) Destroy(go);
        icons.Clear();
    }

    Sprite Sprite(Sprite[] arr, int idx) =>
        (arr != null && idx >= 0 && idx < arr.Length) ? arr[idx] : null;
}
