using UnityEngine;
using TMPro;

namespace Picoteo.JumpSpikes
{
    // Pantalla de antes de empezar: oscurece el juego, invita a tocar y enseña el récord.
    // Quien decide cuándo empieza la partida es el ControladorPrincipal, que llama a Ocultar().
    public class GestorInicio : MonoBehaviour
    {
        [SerializeField] private GameObject panelInicio;
        [SerializeField] private TextMeshProUGUI textoRecord;
        [SerializeField] private GestorPuntuacion gestorPuntuacion;

        void Start()
        {
            panelInicio.SetActive(true);
            textoRecord.text = "Récord: " + gestorPuntuacion.ObtenerRecord();
        }

        public void Ocultar()
        {
            panelInicio.SetActive(false);
        }
    }
}
