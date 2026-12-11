using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class PlayerEquipment : MonoBehaviour
{
    [SerializeField] private GameObject cubeHands;
    [SerializeField] private GameObject knifeHands;
    [SerializeField] private Animation knifeSwing;

    public bool KnifeEquipped { get; private set; }
    public bool IsSwinging => knifeSwing != null && knifeSwing.isPlaying;

    public float PlayKnifeSwing()
    {
        // The middle of the sweep crosses the screen at frame 11 of the 60 fps clip.
        return knifeSwing != null && knifeSwing.Play() ? 11f / 60f : 0f;
    }

    void Awake()
    {
        EquipKnife(false);
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || IsSwinging) return;

        if (keyboard.digit1Key.wasPressedThisFrame) EquipKnife(false);
        else if (keyboard.digit2Key.wasPressedThisFrame) EquipKnife(true);
    }

    void EquipKnife(bool equipKnife)
    {
        KnifeEquipped = equipKnife;

        if (cubeHands != null) cubeHands.SetActive(!equipKnife);
        if (knifeHands != null) knifeHands.SetActive(equipKnife);
    }
}
