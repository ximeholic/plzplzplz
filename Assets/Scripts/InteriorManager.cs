using UnityEngine;
using UnityEngine.SceneManagement;

public class InteriorManager : MonoBehaviour
{
    [Tooltip("Debe coincidir exactamente con el nombre de la escena en Build Settings")]
    public string nombreEscenaInterior = "Interior";

    /// <summary>
    /// Asigna este método al botón "Ver Interior"
    /// </summary>
    public void IrAlInterior()
    {
        SceneManager.LoadScene(nombreEscenaInterior);
    }
}
