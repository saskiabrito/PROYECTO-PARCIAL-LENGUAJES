# Proyecto Unity 2D – Lenguajes de Programación

**Asignatura:** Lenguajes de Programación  
**Fecha de entrega:** 15 de diciembre de 2026  
**Herramientas:** Unity 2022 LTS (o superior) – Plantilla 2D, C#, Git & GitHub  

---

## 🎮 Descripción del Juego
* **PocketQuest:** *Juego parecido a lo que es en Mario Bros*

---

## 👥 Integrantes y Distribución de Roles

| Estudiante | Rol | Responsabilidades Asignadas |
| :--- | :--- | :--- |
| **Briana** | Estudiante A | • **Escena 1** (mecánica propia, objetivo, derrota y conceptos individuales 1, 2, 4 y 6)<br>• **GameManager** persistente (`DontDestroyOnLoad`)<br>• **Eventos y delegados** (Concepto 5)<br>• **Interfaz común** (Concepto 3)<br>• **HUD común** (vidas y puntaje) |
| **Saskia** | Estudiante B | • **Escena 2** (mecánica propia, objetivo, derrota y conceptos individuales 1, 2, 4 y 6)<br>• **Colecciones genéricas y lambdas / LINQ** (Concepto 7)<br>• **Persistencia JSON y manejo de excepciones** (Concepto 8) |
| **Ambas** | Grupo | • **Menú principal** (Jugar, Continuar, Créditos, Salir)<br>• **Escena final** (resumen de partida y retorno al menú)<br>• Integración de escenas y pruebas generales |

### 📝 Historial de cambios en la distribución
* **13/12/2026:** Definición inicial de roles para grupo de 2 integrantes. *(Si realizan algún cambio posterior, anótenlo aquí con fecha).*
*  **14/12/2026:** Corrección de errores en escenas

---

## 📂 Estructura del Proyecto

```text
Assets/
└── Scripts/
    ├── Comun/      # GameManager, HUD, interfaces, guardado JSON y colecciones LINQ
    ├── Briana/     # Scripts exclusivos de la Escena 1
    └── Saskia/     # Scripts exclusivos de la Escena 2
