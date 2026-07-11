# 🎮 DOOM 3D Shooter - Unity Engine Game

![Unity Version](https://img.shields.io/badge/Unity-6%2B-000000?style=for-the-badge&logo=unity&logoColor=white)
![Language](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-Component--Based%20%2F%20Singleton-blue?style=for-the-badge)

Un videojuego de disparos en primera persona (FPS) estilo **DOOM clásico (1993)** desarrollado en **Unity 6** y **C#**, con estética retro 2.5D combinando geometría 3D para el laberinto y Sprites/Billboards para la interfaz y elementos visuales.

---

## ✨ Características Principales

### 🔫 Sistema de Combate Dual
- **Disparo Hitscan (`Raycast` PhysX):** Detección instantánea con precisión paramétrica en tiempo $O(\log n)$, recreando la mecánica balística clásica de DOOM.
- **Proyectiles Físicos 3D (`ProyectilBala.cs`):** Módulo opcional de proyectiles balísticos con velocidad vectorial y colisiones por `OnTriggerEnter`.
- **Efectos Visuales & Sonoros:** Sistema de destello de cañón (*Muzzle Flash*) y efectos de audio espacializados 3D/2D mediante `AudioSource.PlayOneShot`.

### 🧠 Inteligencia Artificial Avanzada (`NavMeshAgent` + A*)
- **Pathfinding A-Star:** Enemigos con navegación autónoma sobre malla transitable (`NavMeshSurface`), esquivando obstáculos dinámicamente con evasión **RVO**.
- **Tipos de Enemigos Paramétricos (`enum TipoEnemigo`):**
  - 🔴 **Normal:** Persecución estándar y disparo a distancia.
  - ⚡ **Corredor Rápido:** Alta velocidad de desplazamiento (`speed = 10f`) y mayor cadencia de ataque.
  - 🧪 **Venenoso / Slow:** Aplica un efecto de ralentización temporal al jugador mediante **Corrutinas asíncronas (`IEnumerator`)** en C#.

### 🏥 Sistemas de Juego & HUD Modular
- **Patrón Singleton (`GameManager.Instance`):** Gestión centralizada del estado de partida, conteo automático de enemigos en escena (`FindObjectsByType`) y control de victoria/derrota con pausas de física (`Time.timeScale = 0`).
- **Sistema Reutilizable de Salud (`Vida.cs`):** Arquitectura modular compartida entre jugador y enemigos.
- **Botiquines Giratorios 3D (`Botiquin.cs`):** Ítems de curación con rotación continua y tope de vida máxima.

---

## 🕹️ Controles del Juego

| Tecla / Acción | Descripción |
| :--- | :--- |
| **W, A, S, D** | Movimiento del personaje en primera persona |
| **Mouse (Rotación)** | Mirar alrededor / Apuntar |
| **Clic Izquierdo (M1)** | Disparar arma principal |
| **R** | Recargar munición |

---

## 🏗️ Estructura del Proyecto

```text
Shooter3DDoom/
├── Assets/
│   ├── Scripts/
│   │   ├── GameManager.cs       # Patrón Singleton y gestión de partida / HUD
│   │   ├── Disparar.cs          # Raycasting Hitscan + Instanciación visual de balas
│   │   ├── EnemigoIA.cs         # Inteligencia Artificial NavMeshAgent + Tipos de Enemigo
│   │   ├── PrimeraPersona.cs    # CharacterController + Corrutinas de ralentización
│   │   ├── Vida.cs              # Sistema modular de salud y daño
│   │   ├── MetaNivel.cs         # Compuerta lógica doble de victoria
│   │   ├── Botiquin.cs          # Recolección de salud y rotación 3D
│   │   └── ProyectilBala.cs     # Balística física opcional
│   ├── Materiales/
│   ├── Prefabs/
│   └── Sprites/
└── ProjectSettings/
```

---

## 👨‍💻 Autor

Desarrollado por **Bernardo Chávez** para el examen práctico de desarrollo de videojuegos en Unity.
