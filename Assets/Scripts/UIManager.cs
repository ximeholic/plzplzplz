using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Pantalla Principal (Escena Menu)")]
    public TextMeshProUGUI textoBienvenida;
    public TextMeshProUGUI textoNombre;
    public TextMeshProUGUI textoPrecio;
    public TextMeshProUGUI textoM2;
    public TextMeshProUGUI textoRecamaras;
    public TextMeshProUGUI textoDescripcion;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        MostrarTextoBienvenida();

        // Suscribirse al evento de datos listos (disparado por el hilo principal en PropertyData)
        if (PropertyData.Instance != null)
            PropertyData.Instance.OnDatosListos += ActualizarUI;
    }

    public void MostrarTextoBienvenida()
    {
        if (textoBienvenida)
            textoBienvenida.text = "Bienvenido\nEscanea la propiedad que quieras ver.";
    }

    public void MostrarTextoDetectado()
    {
        if (textoBienvenida)
            textoBienvenida.text = "Te mostramos con qué cuenta tu próxima casa";
    }

    void ActualizarUI()
    {
        var d = PropertyData.Instance;
        if (textoNombre) textoNombre.text = d.Nombre;
        if (textoPrecio) textoPrecio.text = $"${d.Precio:N0} MXN";
        if (textoM2) textoM2.text = $"{d.M2} m²";
        if (textoRecamaras) textoRecamaras.text = $"{d.Recamaras} recámaras";
        if (textoDescripcion) textoDescripcion.text = d.Descripcion;
    }

    void OnDestroy()
    {
        if (PropertyData.Instance != null)
            PropertyData.Instance.OnDatosListos -= ActualizarUI;
    }
}