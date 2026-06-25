using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;

/// StandOFood → Setup Scene
/// Добавляет игровые объекты-менеджеры к существующей сцене StandOfFood.unity.
/// Кнопки и декорации уже расставлены вручную — этот скрипт только добавляет систему.
public static class SceneBuilder
{
    const string C = "Assets/StandOFood/Customers/";
    const string F = "Assets/StandOFood/Food/";
    const string E = "Assets/StandOFood/Enviroment/";
    const string ExistingScene = "Assets/StandOFood/StandOfFood.unity";

    [MenuItem("StandOFood/Setup Scene")]
    public static void Build()
    {
        var scene = EditorSceneManager.OpenScene(ExistingScene);
        Setup();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ExistingScene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[SceneBuilder] Готово! Смотри инструкцию в Console: заполни ссылки в Inspector.");
    }

    static void Setup()
    {
        EnsureEventSystem();
        EnsureGameManager();
        EnsureFoodSpawner();
        EnsureTraySystem();
        EnsureCustomerQueue();
        EnsureHUD();
        LogInstructions();
    }

    // ── EventSystem ───────────────────────────────────────────────────────────

    static void EnsureEventSystem()
    {
        if (Object.FindObjectOfType<EventSystem>() != null) return;
        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
    }

    // ── GameManager ───────────────────────────────────────────────────────────

    static void EnsureGameManager()
    {
        if (Object.FindObjectOfType<GameManager>() != null) return;
        var go = new GameObject("GameManager");
        go.AddComponent<GameManager>();
    }

    // ── FoodSpawner ───────────────────────────────────────────────────────────

    static void EnsureFoodSpawner()
    {
        if (Object.FindObjectOfType<FoodSpawner>() != null) return;

        var go      = new GameObject("FoodSpawner");
        var spawner = go.AddComponent<FoodSpawner>();
        var so      = new SerializedObject(spawner);

        // Создаём пустые точки спавна (пользователь сам выставит их на сцене)
        so.FindProperty("plateSpawnPoint").objectReferenceValue  = MakePoint(go.transform, "PlateSpawn",  new Vector3(-3f, 1f, 0));
        so.FindProperty("burgerSpawnPoint").objectReferenceValue = MakePoint(go.transform, "BurgerSpawn", new Vector3( 3f, 1f, 0));
        so.FindProperty("coffeeSpawnPoint").objectReferenceValue = MakePoint(go.transform, "CoffeeSpawn", new Vector3(-5f, 1f, 0));
        so.FindProperty("cookieSpawnPoint").objectReferenceValue = MakePoint(go.transform, "CookieSpawn", new Vector3( 5f, 1f, 0));

        // Заполняем бургеры
        string[] burgerNames = { "burger_1", "burger_2", "burger_3", "burger_4", "burger_5" };
        var burgerProp = so.FindProperty("burgerPrefabs");
        burgerProp.arraySize = burgerNames.Length;
        for (int i = 0; i < burgerNames.Length; i++)
            burgerProp.GetArrayElementAtIndex(i).objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<GameObject>($"{F}{burgerNames[i]}.prefab");

        // Тарелки: Red=dish_red, Black=dish_black, White=dish_white
        string[] plateNames = { "dish_red", "dish_black", "dish_white" };
        var plateProp = so.FindProperty("platePrefabs");
        plateProp.arraySize = plateNames.Length;
        for (int i = 0; i < plateNames.Length; i++)
            plateProp.GetArrayElementAtIndex(i).objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<GameObject>($"{F}{plateNames[i]}.prefab");

        // Кофе и печенье
        so.FindProperty("coffeePrefab").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<GameObject>($"{F}Coffee_cup.prefab");
        so.FindProperty("cookiePrefab").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<GameObject>($"{F}cookie.prefab");

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ── TraySystem ────────────────────────────────────────────────────────────

    static void EnsureTraySystem()
    {
        if (Object.FindObjectOfType<TraySystem>() != null) return;

        var trayGO = new GameObject("Tray");
        trayGO.transform.position = new Vector3(0, 0.5f, 0);

        // Визуал подноса — плоский куб
        var mesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mesh.name = "TrayMesh";
        mesh.transform.SetParent(trayGO.transform);
        mesh.transform.localPosition = Vector3.zero;
        mesh.transform.localScale    = new Vector3(1.8f, 0.05f, 0.8f);
        var mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.6f, 0.4f, 0.2f);
        mesh.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(mesh.GetComponent<Collider>());

        var itemRoot = new GameObject("ItemRoot");
        itemRoot.transform.SetParent(trayGO.transform);
        itemRoot.transform.localPosition = new Vector3(-0.6f, 0.1f, 0);

        var tray = trayGO.AddComponent<TraySystem>();
        var so   = new SerializedObject(tray);
        so.FindProperty("trayRenderer").objectReferenceValue   = mesh.GetComponent<Renderer>();
        so.FindProperty("itemDisplayRoot").objectReferenceValue = itemRoot.transform;
        so.FindProperty("itemSpacing").floatValue = 0.35f;
        so.FindProperty("normalColor").colorValue = new Color(0.6f, 0.4f, 0.2f);
        so.FindProperty("readyColor").colorValue  = Color.green;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ── CustomerQueue ─────────────────────────────────────────────────────────

    static void EnsureCustomerQueue()
    {
        if (Object.FindObjectOfType<CustomerQueue>() != null) return;

        var go      = new GameObject("CustomerQueue");
        var queue   = go.AddComponent<CustomerQueue>();
        var so      = new SerializedObject(queue);

        // Заполняем все 9 стикменов
        string[] names = {
            "stickman_1 2", "stickman_2 1", "stickman_3 1",
            "stickman_4 1", "stickman_5 1", "stickman_6 1",
            "stickman_7 1", "stickman_8 1", "stickman_9 1"
        };
        var prefabProp = so.FindProperty("customerPrefabs");
        prefabProp.arraySize = names.Length;
        for (int i = 0; i < names.Length; i++)
            prefabProp.GetArrayElementAtIndex(i).objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<GameObject>($"{C}{names[i]}.prefab");

        so.FindProperty("spawnInterval").floatValue    = 12f;
        so.FindProperty("customerPatience").floatValue = 40f;
        so.FindProperty("maxCustomers").intValue        = 4;

        // Точка спавна — левый край за камерой
        var spawn = new GameObject("CustomerSpawnPoint");
        spawn.transform.SetParent(go.transform);
        spawn.transform.localPosition = new Vector3(-15f, 0, 0);
        so.FindProperty("spawnPoint").objectReferenceValue = spawn.transform;

        // 4 позиции очереди у прилавка
        var qProp = so.FindProperty("queuePositions");
        qProp.arraySize = 4;
        for (int i = 0; i < 4; i++)
        {
            var pos = new GameObject($"QueuePos_{i}");
            pos.transform.SetParent(go.transform);
            // Позиция [0] — у прилавка (ближе к игроку), [1..3] — дальше
            pos.transform.localPosition = new Vector3(3f - i * 1.5f, 0, -2f);
            qProp.GetArrayElementAtIndex(i).objectReferenceValue = pos.transform;
        }

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ── HUD ───────────────────────────────────────────────────────────────────

    static void EnsureHUD()
    {
        if (GameObject.Find("Canvas_HUD") != null) return;

        var go  = new GameObject("Canvas_HUD");
        var cvs = go.AddComponent<Canvas>();
        cvs.renderMode = RenderMode.ScreenSpaceOverlay;
        go.AddComponent<CanvasScaler>();
        go.AddComponent<GraphicRaycaster>();

        var hud = go.AddComponent<GameHUD>();
        var so  = new SerializedObject(hud);

        var moneyGO = MakeTMPLabel(go.transform, "MoneyText", "$0", 32,
                                   new Vector2(-20, -40), new Vector2(1, 1));
        var timeGO  = MakeTMPLabel(go.transform, "TimeText",  "03:00", 32,
                                   new Vector2(0, -40), new Vector2(0.5f, 1));

        so.FindProperty("moneyText").objectReferenceValue = moneyGO;
        so.FindProperty("timeText").objectReferenceValue  = timeGO;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    static Transform MakePoint(Transform parent, string name, Vector3 localPos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.localPosition = localPos;
        return go.transform;
    }

    static TextMeshProUGUI MakeTMPLabel(Transform parent, string name, string text,
        float size, Vector2 pos, Vector2 anchor)
    {
        var go  = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt  = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor; rt.anchorMax = anchor;
        rt.sizeDelta = new Vector2(300, 60);
        rt.anchoredPosition = pos;
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        return tmp;
    }

    static void LogInstructions()
    {
        Debug.Log(@"
=== РУЧНАЯ НАСТРОЙКА (читай внимательно!) ===

1. ИГРОК:
   • Выбери одного стикмена, размести на сцене
   • Добавь компонент PlayerController
   • Создай дочерний пустой объект 'TrayAnchor' (у руки/живота)
   • Заполни: Home Position (пустой GO где стоит игрок по умолчанию)
              Tray = объект Tray из Hierarchy
              TrayAnchor = дочерний объект TrayAnchor

2. АНИМАТОР ПОКУПАТЕЛЕЙ:
   • Window → Animation → Animator → Create
   • Имя: CustomerAnimator
   • Добавь параметр bool 'IsWalking'
   • Состояния: Walk (клип root_walk_bot_remap) + Idle (root_idle_bot_remap)
   • Переходы: IsWalking=true → Walk, IsWalking=false → Idle
   • Назначь каждому стикмен-префабу этот контроллер

3. АНИМАТОР ИГРОКА:
   • Создай ещё один контроллер: PlayerAnimator
   • Параметр bool 'IsMoving'
   • Walk с подносом: root_walk_cart_remap | Idle: root_idle_bot_remap
   • Назначь на объект игрока

4. КНОПКИ (у каждой кнопки):
   • Добавь компонент InteractionButton
   • Выбери ButtonAction (PickPlate/PickBurger/PickCoffee/PickCookie/Serve)
   • Waypoint = пустой GO в 3D куда подходит игрок (создай рядом с каждой кнопкой)

5. ТОЧКИ СПАВНА ЕДЫ (FoodSpawner в Hierarchy):
   • Перемести PlateSpawn → на левый конвейер
   • BurgerSpawn → на правый конвейер
   • CoffeeSpawn → у кофе-машины
   • CookieSpawn → у полки с печеньем

6. ОЧЕРЕДЬ (CustomerQueue в Hierarchy):
   • CustomerSpawnPoint → вынеси влево за камеру
   • QueuePos_0 → у прилавка; QueuePos_1..3 → за ним по линии

7. КНОПКА 'ОТДАТЬ ЗАКАЗ':
   • В CustomerQueue → поле ServeButton → назначь кнопку Serve из сцены

8. ПУЗЫРЬ ЗАКАЗА над покупателями:
   • В каждый стикмен-ПРЕФАБ добавь дочерний Canvas (World Space)
   • На него добавь OrderBubbleUI
   • Создай дочерний объект IconRoot с компонентом HorizontalLayoutGroup
   • Создай префаб IconPrefab: пустой GO с компонентом Image (100x100)
   • Добавь Slider для полоски терпения
   • Заполни спрайты: burgerSprites[0..4], plateSprites[0..2], coffeeSprite, cookieSprite
");
    }
}
