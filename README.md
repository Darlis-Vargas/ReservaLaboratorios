# Sistema de Reserva de Laboratorios

Aplicación de escritorio (Windows Forms, C# .NET 8) para que los docentes reserven laboratorios de computadoras.

**Autor:** Darlis Vargas Ramírez · 2024-2487 · Programación 2, Sección 3

## Arquitectura (3 capas)

| Proyecto | Capa | Contenido |
|---|---|---|
| ReservaLaboratorios.Presentacion | Presentación | `FormPrincipal`, `Program` |
| ReservaLaboratorios.Negocio | Lógica de negocio | Entidades, interfaces, patrones y reglas |
| ReservaLaboratorios.Datos | Acceso a datos | `RepositorioReservasMemoria` |

Presentación → Negocio ← Datos. La capa de negocio no depende de ninguna otra.

## Patrones de diseño

- **Singleton:** `Configuracion` (instituto, horario 08:00–22:00, duración máxima 3 horas).
- **Factory:** `FabricaNotificaciones` crea `NotificacionCorreo` o `NotificacionSMS` según la preferencia del docente.
- **Observer:** `ServicioReservas` notifica a `ObservadorDocente` y `ObservadorEncargado` al confirmar o cancelar una reserva.

## Reglas de negocio (`ValidadorReservas`)

- No se permiten dos reservas del mismo laboratorio que se crucen en horario.
- No se permiten reservas fuera del horario ni más largas que el máximo.

## Cómo ejecutarlo

1. Abrir `ReservaLaboratorios.Presentacion.slnx` en Visual Studio.
2. Establecer `ReservaLaboratorios.Presentacion` como proyecto de inicio.
3. Ejecutar con **Ctrl + F5**.# Sistema de Reserva de Laboratorios

Aplicación de escritorio (Windows Forms, C# .NET 8) para que los docentes reserven laboratorios de computadoras.

**Autor:** Darlis Vargas Ramírez · 2024-2487 · Programación 2, Sección 3

## Arquitectura (3 capas)

| Proyecto | Capa | Contenido |
|---|---|---|
| ReservaLaboratorios.Presentacion | Presentación | `FormPrincipal`, `Program` |
| ReservaLaboratorios.Negocio | Lógica de negocio | Entidades, interfaces, patrones y reglas |
| ReservaLaboratorios.Datos | Acceso a datos | `RepositorioReservasMemoria` |

Presentación → Negocio ← Datos. La capa de negocio no depende de ninguna otra.

## Patrones de diseño

- **Singleton:** `Configuracion` (instituto, horario 08:00–22:00, duración máxima 3 horas).
- **Factory:** `FabricaNotificaciones` crea `NotificacionCorreo` o `NotificacionSMS` según la preferencia del docente.
- **Observer:** `ServicioReservas` notifica a `ObservadorDocente` y `ObservadorEncargado` al confirmar o cancelar una reserva.

## Reglas de negocio (`ValidadorReservas`)

- No se permiten dos reservas del mismo laboratorio que se crucen en horario.
- No se permiten reservas fuera del horario ni más largas que el máximo.

## Cómo ejecutarlo

1. Abrir `ReservaLaboratorios.Presentacion.slnx` en Visual Studio.
2. Establecer `ReservaLaboratorios.Presentacion` como proyecto de inicio.
3. Ejecutar con **Ctrl + F5**.
