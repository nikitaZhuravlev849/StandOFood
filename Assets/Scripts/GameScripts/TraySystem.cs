using System;
using System.Collections.Generic;
using UnityEngine;

public class TraySystem : MonoBehaviour
{
    public static TraySystem Instance { get; private set; }

    [Header("Visual")]
    public Renderer trayRenderer;
    public Color    normalColor = new Color(0.6f, 0.4f, 0.2f);
    public Color    readyColor  = Color.green;

    [Header("Items")]
    public Transform itemDisplayRoot;
    public float itemSpacing = 0.5f;
    public Vector3 itemOffset = new Vector3(0f, 0.1f, 0f);
    public Vector3 itemEuler = Vector3.zero;
    public float itemScale = 1f;

    public bool IsComplete { get; private set; }
    public event Action OnComplete;

    private bool hasBurger, hasPlate, hasExtra;
    private readonly List<GameObject> displayItems = new List<GameObject>();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        SetColor(false);
    }

    public bool TryAddFood(GameObject foodGO)
    {
        var fi = foodGO.GetComponent<FoodItem>();
        if (fi == null) return false;

        switch (fi.category)
        {
            case FoodCategory.Burger when !hasBurger: hasBurger = true; PlaceVisual(foodGO); break;
            case FoodCategory.Plate  when !hasPlate:  hasPlate  = true; PlaceVisual(foodGO); break;
            case FoodCategory.Extra  when !hasExtra:  hasExtra  = true; PlaceVisual(foodGO); break;
            default: return false;
        }

        CheckComplete();
        return true;
    }

    void PlaceVisual(GameObject go)
    {
        go.transform.SetParent(itemDisplayRoot, false);
        go.transform.localPosition = itemOffset + Vector3.right * (displayItems.Count * itemSpacing);
        go.transform.localRotation = Quaternion.Euler(itemEuler);
        go.transform.localScale = Vector3.one * itemScale;
        displayItems.Add(go);
    }

    void CheckComplete()
    {
        var order = CustomerQueue.Instance?.FirstInQueue?.Order;
        if (order == null) return;

        bool needExtra = order.extra != ExtraType.None;
        IsComplete = hasBurger && hasPlate && (!needExtra || hasExtra);
        SetColor(IsComplete);
        if (IsComplete)
        {
            OnComplete?.Invoke();
            CustomerQueue.Instance?.UpdateServeButton();
        }
    }

    public void Clear()
    {
        hasBurger = hasPlate = hasExtra = false;
        IsComplete = false;
        SetColor(false);
        foreach (var go in displayItems) if (go != null) Destroy(go);
        displayItems.Clear();
        CustomerQueue.Instance?.UpdateServeButton();
    }

    void SetColor(bool ready)
    {
        if (trayRenderer != null)
            trayRenderer.material.color = ready ? readyColor : normalColor;
    }
}
