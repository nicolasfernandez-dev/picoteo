using UnityEngine;
using System.Collections.Generic;

namespace Picoteo.JumpSpikes
{
    public class GestorPinchos : MonoBehaviour
    {
        [SerializeField] private GameObject pinchoPrefab;       // arrastra el prefab aquí en el Inspector
        [SerializeField] private Transform paredIzquierda;      // arrastra ParedIzquierda aquí
        [SerializeField] private Transform paredDerecha;        // arrastra ParedDerecha aquí
        [SerializeField] private AjustadorCamara ajustadorCamara; // arrastra la Main Camera aquí

        [Header("Dificultad")]
        [SerializeField] private int pinchosIniciales = 2;      // cuántos aparecen al empezar
        [SerializeField, Range(1, 5)] private int pinchosMaximos = 5; // en la pantalla más baja no caben más de 5
        [SerializeField, Min(1)] private int puntosPorPincho = 12;    // cada cuántos puntos se añade uno

        private List<GameObject> poolPinchos = new List<GameObject>();

        void Start()
        {
            InicializarPool();
            // Al inicio mostramos pinchos en la pared derecha (dirección inicial por defecto)
            CambiarPinchos(1f, 0);
        }

        private void InicializarPool()
        {
            // Nunca hay más pinchos a la vez que el máximo, así que no hace falta crear más
            for (int i = 0; i < pinchosMaximos; i++)
            {
                GameObject nuevoPincho = Instantiate(pinchoPrefab);
                nuevoPincho.SetActive(false); // Nacen apagados
                poolPinchos.Add(nuevoPincho);
            }
        }

        public void CambiarPinchos(float direccionX, int puntos)
        {
            DesactivarPinchosActivos();

            Transform paredObjetivo = direccionX > 0 ? paredDerecha : paredIzquierda;
            List<float> posicionesY = CalcularPosicionesAleatorias(CalcularCantidad(puntos));
            ActivarPinchosEnPared(paredObjetivo, posicionesY);
        }

        private void DesactivarPinchosActivos()
        {
            foreach (GameObject p in poolPinchos)
            {
                p.SetActive(false);
            }
        }


        // Empieza con pocos pinchos y añade uno cada "puntosPorPincho" puntos, hasta el máximo
        private int CalcularCantidad(int puntos)
        {
            return Mathf.Min(pinchosIniciales + puntos / puntosPorPincho, pinchosMaximos);
        }

        private List<float> CalcularPosicionesAleatorias(int cantidad)
        {
            // Los pinchos ocupan todo el alto de la pantalla, dejando 0,5 unidades de margen en cada borde
            float alturaMax = ajustadorCamara.MitadAlto - 0.5f;
            float alturaMin = -alturaMax;
            float separacionMinima = 2f;

            // Reservamos primero la separación obligatoria; lo que sobra se reparte al azar
            float espacioLibre = (alturaMax - alturaMin) - separacionMinima * (cantidad - 1);

            List<float> posiciones = new List<float>();
            for (int i = 0; i < cantidad; i++)
            {
                posiciones.Add(Random.Range(0f, espacioLibre));
            }

            // Ordenados de abajo a arriba, empujamos cada uno "i" separaciones:
            // así dos pinchos vecinos siempre quedan, como poco, a separacionMinima
            posiciones.Sort();
            for (int i = 0; i < cantidad; i++)
            {
                posiciones[i] += alturaMin + i * separacionMinima;
            }

            return posiciones;
        }


        private void ActivarPinchosEnPared(Transform pared, List<float> posicionesY)
        {
            bool esParedDerecha = pared == paredDerecha;
            float haciaDentro = esParedDerecha ? -1f : 1f; // sentido hacia el centro de la pantalla
            float rotacionZ = esParedDerecha ? 90f : -90f;

            // Partimos de la cara interior de la pared, no de su centro:
            // así el grosor de la pared no afecta a dónde salen los pinchos
            float caraInterior = pared.position.x + haciaDentro * pared.localScale.x / 2f;
            float posicionX = caraInterior + haciaDentro * 0.15f;

            foreach (float y in posicionesY)
            {
                GameObject pinchoLibre = ObtenerPinchoInactivo();

                if (pinchoLibre != null)
                {
                    // Sobreescribimos sus transformadas (Posición y Rotación)
                    Vector3 nuevaPosicion = new Vector3(posicionX, y, 0f);
                    pinchoLibre.transform.position = nuevaPosicion;
                    pinchoLibre.transform.rotation = Quaternion.Euler(0f, 0f, rotacionZ);

                    // Lo mostramos en pantalla
                    pinchoLibre.SetActive(true);
                }
            }
        }

        private GameObject ObtenerPinchoInactivo()
        {
            foreach (GameObject p in poolPinchos)
            {
                if (!p.activeInHierarchy)
                {
                    return p;
                }
            }

            return null; // Si llegamos aquí, nos hemos quedado sin pinchos en el Pool
        }
    }
}
