using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Detecta toques sobre los monumentos y avisa al gestor.
/// Tocar fuera de un monumento no hace nada.
/// </summary>
public class ModelTapDetector : MonoBehaviour
{
    private InputAction pressAction;

    private void Awake()
    {
        pressAction = new InputAction("tap", binding: "<Pointer>/press");
        pressAction.performed += ctx =>
        {
            if (ctx.control.device is Pointer device)
                OnTap(device.position.ReadValue());
        };
    }

    private void OnEnable() => pressAction.Enable();

    private void OnDisable() => pressAction.Disable();

    private void OnDestroy() => pressAction.Dispose();

    private void OnTap(Vector2 screenPosition)
    {
        var manager = ScapeGameManager.Instance;
        if (manager == null) return;

        // Los toques sobre botones o el bocadillo no cuentan.
        if (UIHelper.IsPointerOverUI(screenPosition)) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(screenPosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
            manager.TapMonument(hit.collider.GetComponentInParent<ClickableModel>());
    }
}