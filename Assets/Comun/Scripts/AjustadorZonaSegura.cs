using UnityEngine;

namespace Picoteo
{
    // Mantiene un elemento de la interfaz dentro de la zona segura de la pantalla:
    // la parte que no tapan la Dynamic Island, el notch ni la barra de inicio del iPhone.
    // Funciona con elementos colgados directamente del Canvas, que ocupa toda la pantalla.
    [RequireComponent(typeof(RectTransform))]
    public class AjustadorZonaSegura : MonoBehaviour
    {
        private RectTransform rect;
        private Vector2 anclaMinOriginal;
        private Vector2 anclaMaxOriginal;
        private Rect zonaAplicada;
        private Vector2Int pantallaAplicada;

        void Awake()
        {
            rect = GetComponent<RectTransform>();

            // Guardamos las anclas tal y como están en el Inspector, pensadas para la pantalla entera
            anclaMinOriginal = rect.anchorMin;
            anclaMaxOriginal = rect.anchorMax;
            Ajustar();
        }

        void Update()
        {
            // Solo recalculamos si cambia la pantalla (por ejemplo, al girar el móvil)
            bool cambioPantalla = Screen.width != pantallaAplicada.x || Screen.height != pantallaAplicada.y;
            if (cambioPantalla || Screen.safeArea != zonaAplicada) Ajustar();
        }

        private void Ajustar()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;

            zonaAplicada = Screen.safeArea;
            pantallaAplicada = new Vector2Int(Screen.width, Screen.height);

            // Las anclas van de 0 a 1 sobre la pantalla. Pasamos la zona segura a esa misma escala.
            Vector2 seguraMin = new Vector2(zonaAplicada.xMin / Screen.width, zonaAplicada.yMin / Screen.height);
            Vector2 seguraMax = new Vector2(zonaAplicada.xMax / Screen.width, zonaAplicada.yMax / Screen.height);

            // Las anclas originales pasan a medirse sobre la zona segura en vez de sobre la pantalla:
            // un ancla en lo más alto (1) queda justo debajo de la Dynamic Island
            Vector2 tamanoSegura = seguraMax - seguraMin;
            rect.anchorMin = seguraMin + Vector2.Scale(anclaMinOriginal, tamanoSegura);
            rect.anchorMax = seguraMin + Vector2.Scale(anclaMaxOriginal, tamanoSegura);
        }
    }
}
