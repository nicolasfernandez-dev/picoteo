using UnityEngine;
using TMPro;

namespace Picoteo.JumpSpikes
{
    public class GestorPuntuacion : MonoBehaviour
    {
        // Cada minijuego guarda su récord con una clave propia, para no pisarse entre ellos
        private const string ClaveRecord = "JumpSpikes.Record";

        [SerializeField] private TextMeshProUGUI textoPuntuacion;
        private int puntuacionActual = 0;
        private int puntuacionMaxima = 0;

        // Awake se ejecuta antes que cualquier Start: así el récord ya está cargado
        // cuando el panel de inicio lo pide para enseñarlo
        private void Awake()
        {
            // Al iniciar, cargamos el récord guardado en el móvil. Si no existe, por defecto será 0.
            puntuacionMaxima = PlayerPrefs.GetInt(ClaveRecord, 0);
        }

        public void SumarPunto()
        {
            puntuacionActual++;
            ActualizarTextoUI();

            // Si superamos el récord, lo actualizamos y lo guardamos en la memoria del dispositivo
            if (puntuacionActual > puntuacionMaxima)
            {
                puntuacionMaxima = puntuacionActual;
                PlayerPrefs.SetInt(ClaveRecord, puntuacionMaxima);    //PlayerPrefs es una herramienta de Unity para guardar datos muy pequeños directamente en el disco duro o en la memoria del móvil.
                PlayerPrefs.Save(); // Asegura que se guarde en disco
            }
        }

        private void ActualizarTextoUI()
        {
            if (textoPuntuacion != null)
            {
                textoPuntuacion.text = puntuacionActual.ToString();
            }
        }

        // Estos métodos nos servirán más adelante para que la pantalla de UI lea los datos
        public int ObtenerPuntuacionActual()
        {
            return puntuacionActual;
        }

        public int ObtenerRecord()
        {
            return puntuacionMaxima;
        }

    }
}
