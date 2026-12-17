# Pocket Quest

Materia: Lenguajes de Programación | Periodo: 2026-2 | Estado: Completado

## Equipo de trabajo

[Briana Chang](https://github.com/brichang625) · [Saskia Brito](https://github.com/saskiabrito). [Distribución de tareas](#integrantes-y-roles).

## Capturas / Demo

![Primer nivel durante el desarrollo](docs/screenshots/main.png)

Recoge 20 monedas en el primer nivel, supera las ruinas y vuelve al castillo. [Controles y recorrido](#cómo-jugar).

## Funcionalidad

- [x] Controlar el movimiento del primer nivel. [Commit](https://github.com/saskiabrito/PROYECTO-PARCIAL-LENGUAJES/commit/b4c82be20e2d58e741e92556b9f7feaac3cb6f33)
- [x] Gestionar el contacto con las púas. [Commit](https://github.com/saskiabrito/PROYECTO-PARCIAL-LENGUAJES/commit/76a3937a15d09613bb2d33eb84ac45d5e32e37de)
- [x] Mantener el estado del juego hasta la escena final. [Commit](https://github.com/saskiabrito/PROYECTO-PARCIAL-LENGUAJES/commit/0444eb067df8bc8bfa22a926b1cbcc975b1c62a5)

## Tecnologías

`C#` | `Unity 6000.6.9f1` | `JSON`

## Ejecución

```bash
git clone https://github.com/saskiabrito/PROYECTO-PARCIAL-LENGUAJES.git
cd PROYECTO-PARCIAL-LENGUAJES
```

Abre la carpeta clonada en Unity Hub con Unity 6000.6.9f1. Espera a que termine la importación, abre `Assets/Scenes/MenuPrincipal.unity`, pulsa Play y selecciona **Jugar**.

## Métricas de Progreso

| Indicador | Valor |
|---|---:|
| [Commits totales](https://github.com/saskiabrito/PROYECTO-PARCIAL-LENGUAJES/commits/main/) | 45 |
| [Issues](https://github.com/saskiabrito/PROYECTO-PARCIAL-LENGUAJES/issues?q=is%3Aissue) / [PRs fusionados](https://github.com/saskiabrito/PROYECTO-PARCIAL-LENGUAJES/pulls?q=is%3Apr+is%3Amerged) | 0 / 2 |
| Cobertura de pruebas | Sin medir |
| Última actualización | 2026-12-17 |

Rama `main`. Incluye la integración de esta documentación.

## Reflexión y Aprendizajes

- **Habilidades desarrolladas.** Aprendí a conectar la lógica del primer nivel con una interfaz compartida mediante eventos y delegados.

- **Qué funcionó bien.** Centralizar el progreso en GameManager permite que la interfaz muestre los cambios en las monedas al pasar de una escena a otra.

- **Qué se podría mejorar.** Probaría muertes consecutivas cerca de las púas y la recarga de una partida para detectar eventos duplicados o monedas contadas dos veces.

- **Conceptos clave aplicados.** Programación orientada a objetos, encapsulamiento, eventos, delegados y persistencia entre escenas.

---

Juego de plataformas 2D para la asignatura **Lenguajes de Programación**. El aventurero recoge monedas, cruza las ruinas en busca de reliquias y vuelve al castillo para terminar la partida. El proyecto aplica programación orientada a objetos y dirigida por eventos con C# y Unity.

**Entrega** · 15 de diciembre de 2026 en Blackboard

**Versión del proyecto** · Unity 6.6 (`6000.6.9f1`)

## Cómo jugar

Abre la versión integrada de la rama `main` como proyecto en Unity Hub. En Unity, abre [MenuPrincipal.unity](Assets/Scenes/MenuPrincipal.unity), entra en Play y selecciona **Jugar**. **Continuar** recupera el último punto guardado. El menú también incluye **Créditos** y **Salir**.

| Control | Acción |
| --- | --- |
| ← / → | Moverse |
| Espacio | Saltar |
| S o ↓ + dirección | Deslizarse por los túneles bajos |
| ↓ sobre un tubo | Entrar cuando se cumpla el objetivo del nivel |
| E cerca de una palanca | Activarla en el nivel 2 |
| F, J o clic izquierdo | Disparar en el nivel 2 |
| Esc | Pausar, reanudar o volver al menú |
| R en Game Over | Reiniciar el tramo actual |

## Recorrido y estado de la partida

| Escena | Qué ocurre |
| --- | --- |
| [Menú principal](Assets/Scenes/MenuPrincipal.unity) | Inicia una partida, carga un punto guardado, muestra los créditos o sale del juego. |
| [Nivel 1 · Briana](Assets/Scenes/SampleScene.unity) | Deslízate por túneles, esquiva púas y reúne **20 monedas**. Puedes eliminar a los enemigos saltándoles encima. Cuando abras el tubo, sube y pulsa **↓**. |
| [Nivel 2 · Saskia](Assets/Scenes/Escena2.unity) | Dispara a enemigos y bloques, reúne **3 reliquias** y activa **2 palancas**. Sube al tubo de regreso y pulsa **↓**. |
| [Tramo del castillo](Assets/Scenes/FinalNivelA.unity) | El tubo de regreso te deja cerca del castillo. Toca la puerta para terminar la partida. |
| [Resultados](Assets/Scenes/EscenaFinal.unity) | Muestra puntaje, monedas, enemigos eliminados, vidas, tiempo e inventario. Permite jugar de nuevo o volver al menú. |

La partida empieza con **3 corazones**. Cada moneda suma **1 punto**, cada enemigo eliminado suma **al menos 5** y cada corazón perdido resta **3**, con un mínimo de cero puntos. Las reliquias y algunas interacciones también suman puntos. Las púas quitan un corazón por contacto. Perder el último corazón o caer fuera del escenario activa **Game Over**.

El [GameManager](Assets/Scripts/Comun/GameManager.cs) conserva el estado entre escenas y el [HUD](Assets/Scripts/Comun/Hud.cs) muestra las vidas y el puntaje. Las salidas y el resumen leen el mismo estado. El guardado crea puntos de control al entrar al nivel 2 y al salir hacia el castillo. **Jugar** inicia una partida nueva y **Continuar** usa el último punto de control válido.

## Integrantes y roles

| Integrante | Rol | Responsabilidades |
| --- | --- | --- |
| **Briana Chang** | Estudiante A | Nivel 1, GameManager persistente, HUD, eventos y delegados e interfaz compartida. |
| **Saskia Brito** | Estudiante B | Nivel 2, colecciones genéricas y consultas LINQ, guardado JSON y manejo de excepciones. |
| **Ambas** | Grupo | Menú principal, escena final, integración y pruebas del recorrido. |

La distribución inicial para dos integrantes se registró el **13 de diciembre de 2026**. El código está organizado en `Assets/Scripts/Comun`, `Assets/Scripts/Briana` y `Assets/Scripts/Saskia`. Las ramas `ESTUDIANTE-A` y `ESTUDIANTE-B` conservan el trabajo por nivel. `main` incluye ambos niveles y las escenas compartidas.

## Requisitos de programación y evidencia

| N.º | Requisito | Evidencia en el código |
| --- | --- | --- |
| 1 | Clases, encapsulamiento y propiedades | En A, [PatrolEnemy](Assets/Scripts/Briana/PatrolEnemy.cs) usa campos privados con `[SerializeField]` y valida `Distance`. En B, [EnemyBase](Assets/Scripts/Saskia/EnemyBase.cs) valida propiedades como `MaxHealth` y `MoveSpeed`. |
| 2 | Herencia y polimorfismo | En A, [EnemyDamage](Assets/Scripts/Briana/EnemyDamage.cs) define `Move`, que sobrescriben [PatrolEnemy](Assets/Scripts/Briana/PatrolEnemy.cs) y [GuardEnemy](Assets/Scripts/Briana/GuardEnemy.cs). En B, [ChaserDroneEnemy](Assets/Scripts/Saskia/ChaserDroneEnemy.cs) y [TurretSentinelEnemy](Assets/Scripts/Saskia/TurretSentinelEnemy.cs) especializan [EnemyBase](Assets/Scripts/Saskia/EnemyBase.cs). |
| 3 | Interfaz compartida | [IRecolectable](Assets/Scripts/Comun/IRecolectable.cs) se implementa en [CoinPickup](Assets/Scripts/Briana/CoinPickup.cs) del nivel 1 y [RelicPickup](Assets/Scripts/Saskia/RelicPickup.cs) del nivel 2. |
| 4 | Enumeraciones y máquina de estados | En A, [PatrolEnemy](Assets/Scripts/Briana/PatrolEnemy.cs) alterna entre caminar y girar mediante un `enum` y un `switch`. En B, [ChaserDroneEnemy](Assets/Scripts/Saskia/ChaserDroneEnemy.cs) usa estados para decidir cómo actuar. |
| 5 | Eventos y delegados | El [GameManager](Assets/Scripts/Comun/GameManager.cs) publica eventos de vidas, puntaje, monedas e inventario. El [HUD](Assets/Scripts/Comun/Hud.cs) se suscribe en `OnEnable` y se desuscribe en `OnDisable`. |
| 6 | Corrutinas | En A, `Turn()` de [PatrolEnemy](Assets/Scripts/Briana/PatrolEnemy.cs) espera antes de cambiar de dirección. En B, `CountdownRoutine()` de [TimedRunePlate](Assets/Scripts/Saskia/TimedRunePlate.cs) controla el tiempo de activación de la placa. |
| 7 | Colecciones genéricas, lambdas y LINQ | [InventoryRegistry](Assets/Scripts/Comun/InventoryRegistry.cs) almacena objetos en un diccionario y usa `Where`, `OrderBy` y `Sum` para consultar el inventario. |
| 8 | Persistencia y manejo de excepciones | [SaveSystem](Assets/Scripts/Comun/SaveSystem.cs) guarda y recupera `savegame.json` con `JsonUtility` y `File`. Los bloques `try/catch` manejan errores de lectura y archivos dañados. [SaveGameData](Assets/Scripts/Comun/SaveGameData.cs) define los datos guardados. |

[LevelExit](Assets/Scripts/Briana/LevelExit.cs) y [SceneTwoExit](Assets/Scripts/Saskia/SceneTwoExit.cs) verifican los objetivos y llaman a `SceneManager.LoadScene` para conectar los niveles. [FinalSummaryController](Assets/Scripts/Comun/FinalSummaryController.cs) muestra los resultados y permite regresar al menú.

## Reglas de código y autoría

La consigna pide nombres descriptivos con las convenciones de C#, un script por clase, responsabilidades organizadas por carpeta y reutilización de los componentes comunes. Los scripts propios llevan comentarios de propósito y autoría donde corresponde. El historial de Git conserva los aportes de cada integrante, y cada una debe poder explicar y modificar su código durante la defensa.

Los recursos externos están acreditados en el menú y al final de este README. La consigna también pide que la temática sea distinta a la de los demás grupos. Esa comparación queda por confirmar con la clase.

## Créditos

- **Desarrollo** · Briana Chang y Saskia Brito.
- **Gráficos CC0** · *Pixel Platformer* y *Platformer Characters*, de Kenney.
- **Audio CC0** · *Overworld Theme*, de Louswan. *Soundpack 02*, de crazyduckgames. *8-bit Platformer SFX*, de MoxieCat.
