using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public sealed class SceneInstaller : MonoBehaviour
{
    private void Awake()
    {
        BoardSettings settings = Resources.Load<BoardSettings>("BoardSettings");
        if (settings == null) settings = ScriptableObject.CreateInstance<BoardSettings>();
        InputActionAsset actions = Resources.Load<InputActionAsset>("TacticsInput");
        if (actions == null)
        {
            Debug.LogError("TacticsInput input asset is missing.");
            return;
        }

        Camera camera = new GameObject("Board camera").AddComponent<Camera>();
        camera.transform.position = new Vector3(0, 12, 0);
        camera.transform.rotation = Quaternion.Euler(90, 0, 0);
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(.055f, .09f, .12f);
        camera.rect = new Rect(0, .17f, 1, .71f);
        camera.gameObject.tag = "MainCamera";
        camera.gameObject.AddComponent<PhysicsRaycaster>();
        camera.gameObject.AddComponent<BoardCameraFit>().Target = camera;

        Light light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(55, -35, 0);
        light.intensity = 1.1f;
        RenderSettings.ambientLight = new Color(.68f, .72f, .75f);

        GameObject events = new GameObject("Event system");
        events.AddComponent<EventSystem>();
        InputSystemUIInputModule ui = events.AddComponent<InputSystemUIInputModule>();
        ui.leftClick = InputActionReference.Create(actions.FindAction("Select", true));

        Battlefield board = new GameObject("Battlefield").AddComponent<Battlefield>();
        PlayerController player = new GameObject("Player controller").AddComponent<PlayerController>();
        BattleController battle = new GameObject("Battle controller").AddComponent<BattleController>();
        board.Init(battle, settings);
        battle.Init(board, player, settings, actions);
        new GameObject("Game interface").AddComponent<GameInterface>().Init(battle);

        GameObject console = Resources.Load<GameObject>("DebugConsole");
        if (console != null) Instantiate(console);
        else Debug.LogWarning("Debug console prefab is missing. Run Tools > Tactics > Configure console in the Editor.");
    }
}
