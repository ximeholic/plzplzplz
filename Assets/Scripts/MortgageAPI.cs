using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

[System.Serializable]
public class MortgageResponse
{
    public float monthly_payment;
    public float total_interest_paid;
    public float total_amount_paid;
}

public class MortgageAPI : MonoBehaviour
{
    public static MortgageAPI Instance;

    private const string API_KEY = "4ty9DXpVpaSYuVhfwi1KGdhGh7h2uzmU6eOBKkVa";
    private const string BASE_URL = "https://api.api-ninjas.com/v1/mortgagecalculator";

    [Header("UI")]
    public TMP_InputField inputEnganche;
    public TMP_InputField inputAnos;
    public TextMeshProUGUI textoResultado;
    public GameObject loadingIndicator;

    [Header("Datos de respaldo (llenar en Inspector)")]
    [Tooltip("Se usa si Firebase no cargó. Pon el precio de la propiedad aquí.")]
    public long precioRespaldo = 2000000;
    public double tasaRespaldo = 8;
    public int anosRespaldo = 20;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void CalcularHipoteca()
    {
        // ── 1. Intentar tomar datos de Firebase, si no usar respaldo ──
        long precioTotal;
        double tasa;
        int anosPorDefecto;

        bool hayDatosFirebase = PropertyData.Instance != null
                                && PropertyData.Instance.Precio > 0;

        if (hayDatosFirebase)
        {
            precioTotal = PropertyData.Instance.Precio;
            tasa = PropertyData.Instance.TasaInteres;
            anosPorDefecto = (int)PropertyData.Instance.AnosDefault;
            Debug.Log($"[Mortgage] Usando Firebase → precio: {precioTotal}, tasa: {tasa}");
        }
        else
        {
            precioTotal = precioRespaldo;
            tasa = tasaRespaldo;
            anosPorDefecto = anosRespaldo;
            Debug.LogWarning($"[Mortgage] Firebase no disponible → usando respaldo: {precioTotal}");
        }

        // ── 2. Leer enganche del input ──
        string engancheTexto = inputEnganche != null ? inputEnganche.text.Trim() : "";
        if (!float.TryParse(engancheTexto, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out float enganche))
        {
            textoResultado.text = "⚠ Ingresa un enganche válido (solo números).";
            return;
        }

        long montoCredito = precioTotal - (long)enganche;
        if (montoCredito <= 0)
        {
            textoResultado.text = " El enganche cubre el total del inmueble.";
            return;
        }

        // ── 3. Leer años del input (o usar default) ──
        string anosTexto = inputAnos != null ? inputAnos.text.Trim() : "";
        int anos = int.TryParse(anosTexto, out int a) && a > 0 ? a : anosPorDefecto;

        Debug.Log($"[Mortgage] Llamando API → monto: {montoCredito}, tasa: {tasa}, años: {anos}");
        StartCoroutine(ConsultarAPI(montoCredito, tasa, anos));
    }

    IEnumerator ConsultarAPI(long monto, double tasa, int anos)
    {
        // Formatear tasa con punto decimal (la API espera "9.5" no "9,5")
        string tasaStr = tasa.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string url = $"{BASE_URL}?loan_amount={monto}&interest_rate={tasaStr}&duration_years={anos}";
        Debug.Log("[API P5] GET: " + url);

        if (loadingIndicator) loadingIndicator.SetActive(true);
        if (textoResultado) textoResultado.text = "Calculando...";

        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            req.SetRequestHeader("X-Api-Key", API_KEY);
            yield return req.SendWebRequest();

            if (loadingIndicator) loadingIndicator.SetActive(false);

            if (req.result == UnityWebRequest.Result.Success)
            {
                string json = req.downloadHandler.text;
                Debug.Log("[API P5] Respuesta raw: " + json);

                if (string.IsNullOrEmpty(json) || json.Trim() == "[]" || json.Trim() == "{}")
                {
                    textoResultado.text = "⚠ La API no devolvió datos. Revisa los parámetros.";
                    yield break;
                }

                MortgageResponse resp = JsonUtility.FromJson<MortgageResponse>(json);

                if (resp == null || resp.monthly_payment == 0)
                {
                    textoResultado.text = "⚠ No se pudo procesar la respuesta financiera.";
                    yield break;
                }

                textoResultado.text =
                    $"Pago mensual:    ${resp.monthly_payment:N2}\n" +
                    $" Total intereses: ${resp.total_interest_paid:N2}\n" +
                    $" Total a pagar:   ${resp.total_amount_paid:N2}";
            }
            else
            {
                textoResultado.text = $"❌ Error de conexión: {req.error}";
                Debug.LogError($"[API P5] Error: {req.error} | HTTP: {req.responseCode}");
            }
        }
    }
}