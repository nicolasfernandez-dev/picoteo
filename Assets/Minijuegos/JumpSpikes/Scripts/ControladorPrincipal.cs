using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using System.Collections;

namespace Picoteo.JumpSpikes
{
    public class ControladorPrincipal : MonoBehaviour
    {
        // Los estados por los que pasa una partida. Solo se puede estar en uno a la vez.
        private enum EstadoJuego { Esperando, Jugando, Muerto }

        [SerializeField] private float velocidad = 4f; // velocidad inicial
        [SerializeField] private float velocidadMaxima = 7f;
        [SerializeField] private float aumentoPorPunto = 0.04f; // cuánto acelera con cada punto
        [SerializeField] private float fuerzaSalto = 7f;
        [SerializeField] private GestorPinchos gestorPinchos;
        [SerializeField] private GestorPuntuacion gestorPuntuacion;
        [SerializeField] private GestorGameOver gestorGameOver;
        [SerializeField] private GestorInicio gestorInicio;
        [SerializeField] private GestorSonido gestorSonido;
        [SerializeField] private Animator animator;
        [SerializeField] private GameObject jugadorObjeto;
        [SerializeField] private GameObject prefabExplosion;

        private Rigidbody2D rb;
        private EstadoJuego estado = EstadoJuego.Esperando;
        private float velocidadActual;
        private float direccionX = 0f;

        private bool solicitarSalto = false;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            if (animator == null) animator = GetComponent<Animator>();
            rb.gravityScale = 0f;
            velocidadActual = velocidad;

            //gestorPinchos = FindAnyObjectByType<GestorPinchos>();
        }

        void Update()
        {
            // Pointer es "lo que señala": el dedo en el móvil y el ratón en el editor.
            // Es null si no hay ninguno conectado, por eso lo comprobamos antes.
            // wasPressedThisFrame solo es true en el frame en que empieza la pulsación.
            bool tapNuevo = Pointer.current != null && Pointer.current.press.wasPressedThisFrame;

            if (estado == EstadoJuego.Esperando && tapNuevo)
            {
                IniciarJuego();

                //estabaPulsando = pulsandoAhora;
                //return;

            }

            else if (estado == EstadoJuego.Jugando && tapNuevo)
            {
                solicitarSalto = true;
                animator.SetTrigger("jump");
                gestorSonido.ReproducirSalto();
            }
        }

        void FixedUpdate()
        {
            // 2. EJECUTAR LAS FÍSICAS (Siempre en FixedUpdate)
            if (estado != EstadoJuego.Jugando) return;

            // Movimiento horizontal continuo
            rb.linearVelocity = new Vector2(direccionX * velocidadActual, rb.linearVelocity.y);
            rb.angularVelocity = 100f;

            // CONSUMIMOS LA ORDEN: Si se solicitó un salto, lo ejecutamos ahora.
            if (solicitarSalto)
            {
                // Frenamos la caída antes de saltar para que el salto sea siempre idéntico
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(new Vector2(0f, fuerzaSalto), ForceMode2D.Impulse);

                // Apagamos el interruptor hasta que el jugador vuelva a hacer tap
                solicitarSalto = false;
            }
        }

        void IniciarJuego()
        {
            gestorInicio.Ocultar();
            rb.gravityScale = 1f;
            //float mitadPantalla = Screen.width / 2f; de momento no lo uso
            direccionX = 1f; //variable = condicion ? valor_si_true : valor_si_false
            estado = EstadoJuego.Jugando;

        }
        void OnCollisionEnter2D(Collision2D collision)
        {
            // Solo cuentan los choques mientras se juega (evita sumar un punto después de morir)
            if (estado != EstadoJuego.Jugando) return;

            if (collision.gameObject.CompareTag("LimiteMuerte"))
            {
                morir();
            }

            if (collision.gameObject.CompareTag("LimiteLateral"))
            {
                direccionX *= -1f;

                // Primero sumamos el punto, porque la dificultad depende de la puntuación
                gestorPuntuacion.SumarPunto();
                gestorSonido.ReproducirPunto();
                int puntos = gestorPuntuacion.ObtenerPuntuacionActual();

                velocidadActual = Mathf.Min(velocidad + puntos * aumentoPorPunto, velocidadMaxima);
                gestorPinchos.CambiarPinchos(direccionX, puntos);
            }

        }
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Pincho"))
            {
                morir();
            }
        }
        private void morir()
        {
            // Si el juego ya está detenido, no hacemos nada (evita múltiples choques)
            if (estado != EstadoJuego.Jugando) return;

            estado = EstadoJuego.Muerto;
            gestorSonido.ReproducirMuerte();

            // Iniciamos la secuencia de muerte en lugar de parar el tiempo de golpe
            StartCoroutine(SecuenciaMuerte());
        }

        private IEnumerator SecuenciaMuerte()
        {
            // 1. Ocultar al jugador y desactivar sus colisiones para que no vuelva a chocar
            jugadorObjeto.GetComponent<SpriteRenderer>().enabled = false;
            jugadorObjeto.GetComponent<Collider2D>().enabled = false;
            jugadorObjeto.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            jugadorObjeto.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;

            // 2. Instanciar la explosión exactamente donde estaba el jugador
            Instantiate(prefabExplosion, jugadorObjeto.transform.position, Quaternion.identity);

            // 3. Pausa dramática: dejamos que el juego corra durante 1.5 segundos
            yield return new WaitForSeconds(1.5f);

            // 4. Ahora sí, congelamos todo y sacamos la pantalla de Game Over
            Time.timeScale = 0f;
            int puntosActuales = gestorPuntuacion.ObtenerPuntuacionActual();
            int recordActual = gestorPuntuacion.ObtenerRecord();
            gestorGameOver.MostrarPantalla(puntosActuales, recordActual);
        }

    }
}
