using System;
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    [Header("Movement")]
    public float     moveSpeed    = 4f;
    public Transform homePosition;

    [Header("Tray")]
    public TraySystem tray;
    public Transform  trayAnchor;

    [Header("Animation")]
    public Animator animator;

    private bool isBusy;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        if (tray != null && trayAnchor != null)
        {
            tray.transform.SetParent(trayAnchor, false);
            tray.transform.localPosition = Vector3.zero;
            tray.transform.localRotation = Quaternion.identity;
            tray.transform.localScale = Vector3.one;
        }
    }

    public void HandleAction(ButtonAction action, Transform waypoint)
    {
        if (isBusy) return;
        StartCoroutine(DoAction(action, waypoint));
    }

    IEnumerator DoAction(ButtonAction action, Transform waypoint)
    {
        isBusy = true;

        yield return StartCoroutine(WalkTo(waypoint.position));
        ExecuteAction(action);
        yield return new WaitForSeconds(0.4f);

        if (homePosition != null)
            yield return StartCoroutine(WalkTo(homePosition.position));

        isBusy = false;
    }

    IEnumerator WalkTo(Vector3 target)
    {
        SetAnim(true);
        float dir = target.x - transform.position.x;
        if (Mathf.Abs(dir) > 0.05f)
            transform.rotation = Quaternion.Euler(0, dir > 0 ? 90f : 270f, 0);

        while (Vector3.Distance(transform.position, target) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, target, moveSpeed * Time.deltaTime);
            yield return null;
        }
        transform.position = target;
        SetAnim(false);
    }

    void ExecuteAction(ButtonAction action)
    {
        switch (action)
        {
            case ButtonAction.PickPlate:   PickNearest(FoodCategory.Plate);  break;
            case ButtonAction.PickBurger:  PickNearest(FoodCategory.Burger); break;
            case ButtonAction.PickCoffee:
            case ButtonAction.PickCookie:  PickNearest(FoodCategory.Extra);  break;
            case ButtonAction.Serve:       ServeCustomer();                   break;
        }
    }

    void PickNearest(FoodCategory cat)
    {
        FoodItem best     = null;
        float    bestDist = float.MaxValue;

        foreach (var fi in FindObjectsOfType<FoodItem>())
        {
            if (fi.category != cat) continue;
            float d = Vector3.Distance(transform.position, fi.transform.position);
            if (d < bestDist) { bestDist = d; best = fi; }
        }

        if (best == null) return;
        FoodSpawner.Instance?.RemoveFood(best.gameObject);
        tray?.TryAddFood(best.gameObject);
    }

    void ServeCustomer()
    {
        if (tray == null || !tray.IsComplete) return;
        CustomerQueue.Instance?.FirstInQueue?.Serve();
        tray.Clear();
    }

    void SetAnim(bool moving)
    {
        if (animator != null) animator.SetBool("IsMoving", moving);
    }
}
