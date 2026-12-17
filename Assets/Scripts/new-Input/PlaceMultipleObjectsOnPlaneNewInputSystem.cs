using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;

/// <summary>
/// For tutorial video, see my YouTube channel: <seealso href="https://www.youtube.com/@xiennastudio">YouTube channel</seealso>
/// How to use this script:
/// - Add ARPlaneManager to XROrigin GameObject.
/// - Add ARRaycastManager to XROrigin GameObject.
/// - Create Input Actions in Unity.
/// - Attach this script to XROrigin GameObject.
/// - Add the MonumentData assets to <see cref="monuments"/>
/// - Create a new input system called TouchControls that has the <Pointer>/press as the binding. 
/// 
/// Touch to place the next monument on the touch position.
/// Will only placed the object if the touch position is on detected trackables.
/// Will spawn a new object on the touch position.
/// Using Unity new input system with the input system created in Unity.
/// </summary>
[HelpURL("https://youtu.be/HkNVp04GOEI")]
[RequireComponent(typeof(ARRaycastManager))]
public class PlaceMultipleObjectsOnPlaneNewInputSystem : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Los monumentos, en el orden en que aparecen. Máximo 3.")]
    MonumentData[] monuments;

    /// <summary>
    /// The input touch control.
    /// </summary>
    TouchControls controls;

    ARRaycastManager aRRaycastManager;
    List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private void Awake()
    {
        aRRaycastManager = GetComponent<ARRaycastManager>();

        controls = new TouchControls();
        // If there is touch input being performed. call the OnPress function.
        controls.control.touch.performed += ctx =>
        {
            if (ctx.control.device is Pointer device)
            {
                OnPress(device.position.ReadValue());
            }
        };
    }

    private void Start()
    {
        if (ScapeGameManager.Instance != null)
            ScapeGameManager.Instance.SetTotalMonuments(Mathf.Min(monuments.Length, 3));
    }

    private void OnEnable()
    {
        controls.control.Enable();
    }

    private void OnDisable()
    {
        controls.control.Disable();
    }

    void OnPress(Vector3 position)
    {
        var manager = ScapeGameManager.Instance;

        // Solo en modo edición y mientras queden monumentos por colocar.
        if (manager == null || manager.State != GameState.Placing ||
            manager.PlacedCount >= manager.TotalMonuments)
            return;

        // Si el toque es sobre un boton de la UI, no se coloca nada.
        if (UIHelper.IsPointerOverUI(position))
            return;

        // Check if the raycast hit any trackables.
        if (aRRaycastManager.Raycast(position, hits, TrackableType.PlaneWithinPolygon))
        {
            // Raycast hits are sorted by distance, so the first hit means the closest.
            var hitPose = hits[0].pose;
            MonumentData data = monuments[manager.PlacedCount];

            GameObject spawned = Instantiate(data.prefab, hitPose.position, Quaternion.identity);

            // Primero el collider y luego el giro, para que la caja se ajuste al modelo.
            ClickableModel.EnsureOn(spawned, data);

            // To make the spawned object always look at the camera. Delete if not needed.
            Vector3 lookPos = Camera.main.transform.position - spawned.transform.position;
            lookPos.y = 0;
            spawned.transform.rotation = Quaternion.LookRotation(lookPos);

            manager.RegisterPlaced(data);
        }
    }
}