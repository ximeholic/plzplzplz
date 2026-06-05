using UnityEngine;
using Vuforia;

public class ImageTargetHandler : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Debe coincidir exactamente con el nodo en Firebase")]
    public string imageTargetName = "forlist"; // ← cambia según tu target

    [Header("Referencias")]
    public GameObject modelo3D;           // hijo 3D que aparece sobre el target
    public GameObject panelInfoUI;        // panel con nombre, precio, m2, etc.
    public GameObject botonVerInterior;   // botón "Ver Interior"

    private ObserverBehaviour observerBehaviour;

    void Start()
    {
        // === PROCESO P2: suscripción a eventos de Vuforia ===
        observerBehaviour = GetComponent<ObserverBehaviour>();
        if (observerBehaviour != null)
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;

        // Todo oculto al inicio
        if (modelo3D) modelo3D.SetActive(false);
        if (panelInfoUI) panelInfoUI.SetActive(false);
        if (botonVerInterior) botonVerInterior.SetActive(false);
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        bool detectado = status.Status == Status.TRACKED ||
                         status.Status == Status.EXTENDED_TRACKED;

        if (detectado) OnDetectado();
        else OnPerdido();
    }

    void OnDetectado()
    {
        Debug.Log($"[Vuforia P2] Target detectado: {imageTargetName}");

        if (modelo3D) modelo3D.SetActive(true);
        if (panelInfoUI) panelInfoUI.SetActive(true);
        if (botonVerInterior) botonVerInterior.SetActive(true);

        // Cargar datos del inmueble desde Firebase
        PropertyData.Instance?.CargarInmueble(imageTargetName);

        // Cambiar texto de bienvenida
        UIManager.Instance?.MostrarTextoDetectado();
    }

    void OnPerdido()
    {
        Debug.Log("[Vuforia P2] Target perdido.");

        if (modelo3D) modelo3D.SetActive(false);
        if (panelInfoUI) panelInfoUI.SetActive(false);
        if (botonVerInterior) botonVerInterior.SetActive(false);

        UIManager.Instance?.MostrarTextoBienvenida();
    }

    void OnDestroy()
    {
        if (observerBehaviour != null)
            observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
    }
}
