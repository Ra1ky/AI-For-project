using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class PlayerTakedown : MonoBehaviour
{
    private const string PromptText = "Press F to kill";
    private const float RearDotThreshold = -0.5f;

    [SerializeField, Min(0.1f)] private float range = 1.25f;

    private GuardAI target;
    private PlayerEquipment equipment;
    private GUIStyle promptStyle;

    void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
    }

    void LateUpdate()
    {
        bool available = equipment == null || (equipment.KnifeEquipped && !equipment.IsSwinging);
        target = available ? FindTarget() : null;
        if (target != null && Keyboard.current?.fKey.wasPressedThisFrame == true)
        {
            target.TakeDown(equipment != null ? equipment.PlayKnifeSwing() : 0f);
            target = null;
        }
    }

    GuardAI FindTarget()
    {
        GuardAI nearest = null;
        float nearestDistance = range * range;

        foreach (GuardAI guard in AlertSystem.ActiveGuards)
        {
            if (guard == null || !guard.CanBeTakenDown) continue;

            Vector3 offset = transform.position - guard.transform.position;
            float distance = offset.sqrMagnitude;
            if (distance > nearestDistance) continue;

            Vector3 toPlayer = Vector3.ProjectOnPlane(offset, Vector3.up);
            Vector3 forward = Vector3.ProjectOnPlane(guard.transform.forward, Vector3.up).normalized;
            if (toPlayer.sqrMagnitude == 0f || Vector3.Dot(forward, toPlayer.normalized) > RearDotThreshold) continue;

            if (Physics.Linecast(transform.position, guard.transform.position,
                    guard.obstacleMask, QueryTriggerInteraction.Ignore)) continue;

            nearest = guard;
            nearestDistance = distance;
        }

        return nearest;
    }

    void OnGUI()
    {
        if (target == null) return;

        if (promptStyle == null)
        {
            promptStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
            };
            promptStyle.normal.textColor = Color.white;
        }

        promptStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height / 45f), 16, 28);
        float width = promptStyle.fontSize * 10f;
        float height = promptStyle.fontSize * 2f;
        var area = new Rect((Screen.width - width) * 0.5f, Screen.height * 0.78f, width, height);
        GUI.Box(area, PromptText, promptStyle);
    }
}
