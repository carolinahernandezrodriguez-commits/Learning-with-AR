using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// En estado Jugando detecta los toques en pantalla:
/// - Si tocas un modelo: +1 punto.
/// - Si tocas otra cosa (que no sea UI): -1 punto, sin bajar de 0.
/// </summary>
public class ModelTapDetector : MonoBehaviour
{
    private const int HitPoints = 1;
    private const int MissPoints = -1;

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
        if (manager == null || manager.State != GameState.Playing) return;

        // Los toques sobre botones no cuentan.
        if (UIHelper.IsPointerOverUI(screenPosition)) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(screenPosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            var model = hit.collider.GetComponentInParent<ClickableModel>();
            if (model != null)
            {
                manager.AddPoints(model.Points * HitPoints);
                model.OnHit();
                return;
            }
        }

        manager.AddPoints(MissPoints);
    }
}
