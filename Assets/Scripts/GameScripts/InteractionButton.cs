using UnityEngine;
using UnityEngine.UI;

public enum ButtonAction
{
    PickPlate,
    PickBurger,
    PickCoffee,
    PickCookie,
    Serve
}

[RequireComponent(typeof(Button))]
public class InteractionButton : MonoBehaviour
{
    [Tooltip("Действие при нажатии кнопки")]
    public ButtonAction action;

    [Tooltip("Точка в 3D-сцене куда подходит игрок")]
    public Transform waypoint;

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        if (PlayerController.Instance == null) return;

        if (action == ButtonAction.Serve)
        {
            if (TraySystem.Instance == null || !TraySystem.Instance.IsComplete) return;
        }

        var target = waypoint != null ? waypoint : transform;
        PlayerController.Instance.HandleAction(action, target);
    }
}
