using System;
using System.Collections;
using UnityEngine;

public enum CustomerState { Walking, WaitingInQueue, Leaving }

public class CustomerAI : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 2.5f;

    [Header("Animation")]
    public Animator animator;

    public OrderData      Order             { get; private set; }
    public CustomerState  State             { get; private set; }
    public float          PatienceMax       { get; private set; }
    public float          PatienceRemaining { get; private set; }

    public event Action<CustomerAI> OnServed;
    public event Action<CustomerAI> OnLeft;

    private OrderBubbleUI bubble;

    void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        bubble = GetComponentInChildren<OrderBubbleUI>();
    }

    public void Init(OrderData order, float patience)
    {
        Order             = order;
        PatienceMax       = patience;
        PatienceRemaining = patience;
    }

    public void StartPatience() => InvokeRepeating(nameof(TickPatience), 1f, 1f);

    void TickPatience()
    {
        if (State != CustomerState.WaitingInQueue) return;
        PatienceRemaining -= 1f;
        if (PatienceRemaining <= 0f) LeaveAngry();
    }

    public void WalkTo(Vector3 target, Action onDone = null)
    {
        StopAllCoroutines();
        StartCoroutine(WalkRoutine(target, onDone));
    }

    IEnumerator WalkRoutine(Vector3 target, Action onDone)
    {
        State = CustomerState.Walking;
        SetWalkAnim(true);

        float dir = target.x - transform.position.x;
        if (Mathf.Abs(dir) > 0.01f)
            transform.rotation = Quaternion.Euler(0, dir > 0 ? 90f : 270f, 0);

        while (Vector3.Distance(transform.position, target) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, target, walkSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = target;
        State = CustomerState.WaitingInQueue;
        SetWalkAnim(false);
        onDone?.Invoke();
    }

    public void ShowOrderBubble() => bubble?.Show(Order);
    public void HideOrderBubble() => bubble?.Hide();

    public void Serve()
    {
        if (State == CustomerState.Leaving) return;
        CancelInvoke(nameof(TickPatience));
        HideOrderBubble();
        GameManager.Instance?.AddMoney(Order.price);
        Leave(true);
    }

    void LeaveAngry()
    {
        CancelInvoke(nameof(TickPatience));
        HideOrderBubble();
        Leave(false);
    }

    void Leave(bool happy)
    {
        State = CustomerState.Leaving;
        WalkTo(transform.position + Vector3.right * 25f,
            () =>
            {
                if (happy) OnServed?.Invoke(this);
                else       OnLeft?.Invoke(this);
                Destroy(gameObject);
            });
    }

    void SetWalkAnim(bool walking)
    {
        if (animator != null) animator.SetBool("IsWalking", walking);
    }
}
