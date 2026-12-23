using UnityEngine;

namespace Picoteo.JumpSpikes
{
    // Adapta el nivel a la pantalla: el ancho de juego es siempre el mismo y el alto
    // es el de cada móvil, con el techo y el suelo justo en los bordes de la pantalla.
    [RequireComponent(typeof(Camera))]
    public class AjustadorCamara : MonoBehaviour
    {
        [SerializeField] private float anchoNivel = 5.625f; // distancia entre las caras interiores de las paredes
        [SerializeField] private float altoMinimo = 10f;    // en pantallas anchas (tablets) nunca bajamos de este alto
        [SerializeField] private Transform muroArriba;
        [SerializeField] private Transform muroAbajo;

        // Distancia del centro al borde superior (o inferior) de la pantalla. Otros scripts solo pueden leerla.
        public float MitadAlto { get; private set; }

        private Camera camara;
        private float aspectoAplicado = 0f;

        void Awake()
        {
            camara = GetComponent<Camera>();
            Ajustar();
        }

        void Update()
        {
            // Solo recalculamos si la pantalla cambia de forma (pantalla dividida, plegables...)
            if (!Mathf.Approximately(camara.aspect, aspectoAplicado)) Ajustar();
        }

        private void Ajustar()
        {
            aspectoAplicado = camara.aspect; // ancho / alto de la pantalla

            // orthographicSize es la MITAD del alto visible. El ancho visible sale de alto * aspecto.
            float tamanoPorAlto = altoMinimo / 2f;
            float tamanoPorAncho = anchoNivel / 2f / aspectoAplicado;

            // Nos quedamos con el mayor: es el único que garantiza que caben el alto Y el ancho
            MitadAlto = Mathf.Max(tamanoPorAlto, tamanoPorAncho);
            camara.orthographicSize = MitadAlto;

            ColocarMuro(muroArriba, 1f);
            ColocarMuro(muroAbajo, -1f);
        }

        // lado: 1 = arriba, -1 = abajo
        private void ColocarMuro(Transform muro, float lado)
        {
            // La posición es el CENTRO del muro: sumamos la mitad de su grosor para que
            // sea su cara interior la que coincida con el borde de la pantalla
            float y = lado * (MitadAlto + muro.localScale.y / 2f);
            muro.position = new Vector3(muro.position.x, y, muro.position.z);
        }
    }
}
