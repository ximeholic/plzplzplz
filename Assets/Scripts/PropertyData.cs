using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using UnityEngine;
using System;
using System.Threading;

public class PropertyData : MonoBehaviour
{
    public static PropertyData Instance;

    private DatabaseReference reference;
    public bool FirebaseReady { get; private set; } = false;

    // Datos del inmueble actual (escritos por el hilo secundario)
    public string Nombre;
    public long   Precio;
    public long   M2;
    public long   Recamaras;
    public string Descripcion;
    public double TasaInteres;
    public long   AnosDefault;

    // === SINCRONIZACIÓN P1: bandera volatile para comunicar hilo secundario → principal ===
    private volatile bool datosProcesados = false;

    // Evento que avisa a la UI cuando los datos están listos
    public event Action OnDatosListos;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        // === PROCESO P3: inicialización de Firebase ===
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                reference = FirebaseDatabase.DefaultInstance.RootReference;
                FirebaseReady = true;
                Debug.Log("[Firebase P3] Conexión lista.");
            }
            else
            {
                Debug.LogError("[Firebase P3] Error: " + task.Result);
            }
        });
    }

    void Update()
    {
        // === SINCRONIZACIÓN P1: el hilo principal revisa la bandera y dispara el evento de UI ===
        // Solo el hilo principal puede tocar GameObjects y componentes de Unity.
        if (datosProcesados)
        {
            datosProcesados = false;
            OnDatosListos?.Invoke();
        }
    }

    /// <summary>
    /// Llama esto cuando Vuforia detecta un image target.
    /// imageTargetName debe coincidir con el nodo en Firebase (ej: "forlist")
    /// </summary>
    public void CargarInmueble(string imageTargetName)
    {
        if (!FirebaseReady) { Debug.LogWarning("[Firebase P3] Firebase no está listo."); return; }

        // === PROCESO P3: lectura del nodo específico en Firebase ===
        reference.Child("inmuebles").Child(imageTargetName)
            .GetValueAsync().ContinueWithOnMainThread(t =>
        {
            if (t.IsCompleted && t.Result.Exists)
            {
                var data = t.Result;

                // Extraer valores crudos en el hilo principal antes de pasarlos al secundario
                string nombreRaw  = data.Child("nombre").Value?.ToString() ?? "";
                long   precioRaw  = Convert.ToInt64(data.Child("precio").Value ?? 0L);
                long   m2Raw      = Convert.ToInt64(data.Child("m2").Value ?? 0L);
                long   recRaw     = Convert.ToInt64(data.Child("recamaras").Value ?? 0L);
                string descRaw    = data.Child("descripcion").Value?.ToString() ?? "";
                double tasaRaw    = Convert.ToDouble(data.Child("tasaInteres").Value ?? 9.5);
                long   anosRaw    = Convert.ToInt64(data.Child("anosDefault").Value ?? 20L);

                // === PROCESO P1: hilo secundario para procesar y validar los datos ===
                // Justificación: el formateo, limpieza y validación de los datos recibidos
                // de Firebase se delega a un hilo secundario para no bloquear el hilo
                // principal de Unity (render y UI). El hilo secundario NO toca ningún
                // objeto ni componente de Unity.
                Thread workerThread = new Thread(() =>
                {
                    // Procesamiento en hilo secundario (sin tocar Unity API)
                    Nombre      = nombreRaw.Trim();
                    Precio      = precioRaw  > 0 ? precioRaw  : 0;
                    M2          = m2Raw      > 0 ? m2Raw      : 0;
                    Recamaras   = recRaw     > 0 ? recRaw     : 0;
                    Descripcion = descRaw.Trim();
                    TasaInteres = tasaRaw    > 0 ? tasaRaw    : 9.5;
                    AnosDefault = anosRaw    > 0 ? anosRaw    : 20;

                    Debug.Log($"[Hilo P1] Datos procesados: {Nombre}, ${Precio}");

                    // Señal de sincronización para el hilo principal
                    datosProcesados = true;
                })
                { IsBackground = true };

                workerThread.Start();
            }
            else
            {
                Debug.LogWarning($"[Firebase P3] No se encontró: inmuebles/{imageTargetName}");
            }
        });
    }
}