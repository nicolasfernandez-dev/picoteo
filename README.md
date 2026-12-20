# Picoteo

Juego para móvil hecho en Unity que reúne minijuegos cortos de todo tipo. Es un proyecto personal en desarrollo y, de momento, incluye un minijuego.

## Minijuegos

### Jump Spikes

Toca la pantalla para saltar, rebota de pared en pared y no toques los pinchos, el techo ni el suelo.

- Cada rebote en una pared suma un punto y cambia los pinchos de sitio.
- Cuantos más puntos llevas, más rápido vas y más pinchos aparecen.
- El récord se guarda en el dispositivo.
- El nivel se adapta al tamaño de cada pantalla.

## Cómo abrirlo

Necesitas Unity **6000.4.4f1**, que se instala desde Unity Hub.

1. Clona el repositorio:
   ```
   git clone https://github.com/nicolasfernandez-dev/picoteo.git
   ```
2. En Unity Hub, añade la carpeta `picoteo` y abre el proyecto.
3. Abre la escena `Assets/Minijuegos/JumpSpikes/Scenes/JumpSpikes.unity`.
4. En la pestaña Game, elige un formato vertical, como 9:16.
5. Pulsa Play. El clic del ratón hace de toque.

## Estructura

```
Assets/
├── Comun/          fuentes y sprites compartidos entre minijuegos
└── Minijuegos/
    └── JumpSpikes/ escena, scripts, animaciones y sonidos del minijuego
```

Cada minijuego tiene su propia carpeta dentro de `Minijuegos`.

## Tecnologías

- Unity 6 con Universal Render Pipeline (2D)
- C#
- Input System
- TextMesh Pro

## Créditos

Sprites de [Kenney](https://www.kenney.nl/).
