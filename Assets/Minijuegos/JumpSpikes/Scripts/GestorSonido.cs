using UnityEngine;

namespace Picoteo.JumpSpikes
{
    // Único sitio desde el que suenan los efectos del juego
    [RequireComponent(typeof(AudioSource))]
    public class GestorSonido : MonoBehaviour
    {
        [SerializeField] private AudioClip sonidoSalto;
        [SerializeField] private AudioClip sonidoPunto;
        [SerializeField] private AudioClip sonidoMuerte;

        private AudioSource fuente;

        void Awake()
        {
            fuente = GetComponent<AudioSource>();
        }

        // PlayOneShot permite que varios sonidos se solapen. Con Play(), cada uno cortaría al anterior.
        public void ReproducirSalto() => fuente.PlayOneShot(sonidoSalto);
        public void ReproducirPunto() => fuente.PlayOneShot(sonidoPunto);
        public void ReproducirMuerte() => fuente.PlayOneShot(sonidoMuerte);
    }
}
