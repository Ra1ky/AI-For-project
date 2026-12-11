using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField] private Camera firstCamera;
    [SerializeField] private Camera secondCamera;

    private bool usingSecondCamera;

    private void Start()
    {
        if (firstCamera == null || secondCamera == null || firstCamera == secondCamera)
        {
            Debug.LogError("CameraSwitcher.", this);
            enabled = false;
            return;
        }

        SetCameraActive(secondCamera, false);
        SetCameraActive(firstCamera, true);
    }

    private void Update()
    {
#if ENABLE_INPUT_SYSTEM
        if (UnityEngine.InputSystem.Keyboard.current?.cKey.wasPressedThisFrame == true)
            SwitchCamera();
#elif ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.C))
            SwitchCamera();
#endif
    }

    public void SwitchCamera()
    {
        if (!isActiveAndEnabled)
            return;

        Camera currentCamera = usingSecondCamera ? secondCamera : firstCamera;
        Camera nextCamera = usingSecondCamera ? firstCamera : secondCamera;

        SetCameraActive(currentCamera, false);
        SetCameraActive(nextCamera, true);
        usingSecondCamera = !usingSecondCamera;
    }

    private static void SetCameraActive(Camera camera, bool active)
    {
        camera.enabled = active;

        if (camera.TryGetComponent<AudioListener>(out var listener))
            listener.enabled = active;
    }
}