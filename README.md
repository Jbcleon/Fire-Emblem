# Fire Emblem — Simulador de combate

Proyecto académico de **IIC2113 · Diseño Detallado de Software**, desarrollado en **C# y .NET 8**. Implementa combates por turnos inspirados en Fire Emblem, con equipos, ventajas de armas, habilidades y efectos sobre las estadísticas.

El foco del proyecto es modelar reglas de combate y organizar una implementación extensible aplicando principios de **Clean Code**.

## Requisitos

- SDK de **.NET 8**.
- Una terminal; opcionalmente, un IDE compatible con C#.

## Ejecución

Desde la raíz del repositorio:

```bash
git clone https://github.com/Jbcleon/Fire-Emblem.git
cd Fire-Emblem
dotnet restore Fire-Emblem.sln
dotnet build Fire-Emblem.sln
dotnet run --project Fire-Emblem/Fire-Emblem.csproj
```

La aplicación inicia un **reproductor interactivo de casos de prueba**: permite seleccionar un grupo de `data/*-Tests` y luego un caso. Al presionar Enter avanza con las entradas del caso y compara la salida con la esperada.

Para jugar ingresando las acciones por consola, reemplazar `View.BuildManualTestingView(test)` por `View.BuildConsoleView()` en [Program.cs](Fire-Emblem/Controller/Program.cs). La selección inicial del caso determina la carpeta de equipos utilizada.

Ejecutar desde la raíz es necesario porque el programa carga rutas relativas como `data/` y `characters.json`.

## Organización

| Ruta | Responsabilidad |
| --- | --- |
| [Fire-Emblem/Controller](Fire-Emblem/Controller) | Coordina partidas, rondas, ataques y resolución del combate. |
| [Fire-Emblem/Model](Fire-Emblem/Model) | Define unidades, equipos, estadísticas, condiciones y efectos de habilidades. |
| [Fire-Emblem-Views](Fire-Emblem-Views) | Abstrae la entrada y salida para consola y pruebas. |
| [Fire-Emblem.Tests](Fire-Emblem.Tests) | Contiene pruebas parametrizadas con xUnit. |
| [data](data) | Contiene equipos y guiones de prueba de las entregas. |

La lógica principal del modelo y los controladores está dentro de `Fire-Emblem/`. Las carpetas adicionales `Fire-Emblem-Models/` y `Fire-Emblem-Controllers/` también forman parte del repositorio.

## Clean Code en el proyecto

- **Nombres que expresan intención:** clases como `DamageCalculator`, `WinnerDeterminer` y `TeamBuilder` describen su propósito.
- **Responsabilidades acotadas:** el cálculo de daño, la construcción de equipos y la coordinación de rondas se distribuyen en componentes específicos.
- **Separación de lógica y presentación:** las vistas permiten cambiar la interacción sin incorporarla a las reglas de combate.
- **Polimorfismo y composición:** [ICondition](Fire-Emblem/Model/Conditions/ICondition.cs) define `IsMet()`; [ConditionEffectPair](Fire-Emblem/Model/ConditionEffectPair.cs) combina una condición con un efecto y lo aplica cuando corresponde.
- **Pruebas de comportamiento:** los guiones comparan la salida de una partida con un resultado esperado, ayudando a detectar regresiones al refactorizar.

Al extender el proyecto, conviene reutilizar las abstracciones de condiciones y efectos, mantener métodos enfocados en una tarea y comprobar que las reglas existentes siguen funcionando.

## Pruebas

```bash
dotnet test Fire-Emblem.Tests/Fire-Emblem.Tests.csproj
```

La suite usa **xUnit** y cubre casos de las entregas E1 a E4, incluyendo equipos inválidos, combate y combinaciones de habilidades. Los resultados dependen de ejecutar la suite sobre los datos incluidos; este README no presupone que todos los casos estén aprobados.

## Contexto

Este repositorio conserva un trabajo de curso y sus recursos de apoyo. Fire Emblem es una franquicia de Nintendo e Intelligent Systems; este proyecto académico no está afiliado a sus titulares.
