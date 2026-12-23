using UnityEngine;

namespace Picoteo
{
    // Ajustes que valen para todo Picoteo. No hace falta ponerlo en ninguna escena:
    // RuntimeInitializeOnLoadMethod hace que Unity lo ejecute solo al arrancar el juego.
    public static class ConfiguracionInicial
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Aplicar()
        {
            // En móvil, si no se le dice otra cosa, Unity dibuja a 30 fotogramas por segundo
            Application.targetFrameRate = 60;
        }
    }
}
