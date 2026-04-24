// ============================================================
// AsyncServices/ClinicaAsyncService.cs  –  TASK 1, 2, 3, 4, 5
// Implementación de programación asíncrona en la clínica.
//
// CUÁNDO USAR async/await (TASK 1):
// Úsalo cuando una operación tarda en completarse y no quieres
// bloquear el hilo principal mientras espera. Ejemplos reales:
//   - Llamadas a bases de datos
//   - Peticiones a APIs externas
//   - Lectura/escritura de archivos grandes
//   - Envío de correos o notificaciones
//
// SÍNCRONO vs ASÍNCRONO (TASK 1):
// Síncrono:  el programa espera parado hasta que termina
// Asíncrono: el programa puede seguir haciendo cosas mientras espera
// ============================================================

namespace VeterinariaM5S5.AsyncServices;

/// <summary>
/// Servicio que simula operaciones asíncronas de la clínica.
/// Todos los métodos asíncronos terminan en "Async" (TASK 5 – convención).
/// </summary>
public class ClinicaAsyncService
{
    // ─────────────────────────────────────────────────────────
    // TASK 2 – Método asíncrono con async/await
    // ─────────────────────────────────────────────────────────

    /// <summary>
    /// Simula el registro de un paciente con una operación que tarda.
    /// Task.Delay simula una llamada a base de datos o API externa.
    /// </summary>
    // BUENA PRÁCTICA (TASK 5): nombre descriptivo terminado en Async
    public async Task RegistrarPacienteAsync(string nombrePaciente)
    {
        // Mensaje ANTES de la operación
        Console.WriteLine($"  [INICIO] Registrando paciente: {nombrePaciente}...");

        // await libera el hilo mientras espera — no bloquea la app
        // .Result o .Wait() SÍ bloquearían — EVITAR (TASK 5)
        await Task.Delay(2000); // simula 2 segundos de espera

        // Mensaje DESPUÉS de la operación
        Console.WriteLine($"  [FIN]    Paciente '{nombrePaciente}' registrado correctamente.");
    }

    // ─────────────────────────────────────────────────────────
    // TASK 3 – Tareas paralelas con Task.Run
    // ─────────────────────────────────────────────────────────

    /// <summary>
    /// Simula cargar el historial clínico de una mascota.
    /// Se ejecuta en segundo plano con Task.Run.
    /// </summary>
    public async Task CargarHistorialAsync(string nombreMascota)
    {
        await Task.Run(async () =>
        {
            Console.WriteLine($"  [HISTORIAL]  Cargando historial de {nombreMascota}...");
            await Task.Delay(3000); // simula 3 segundos
            Console.WriteLine($"  [HISTORIAL]  Historial de {nombreMascota} cargado.");
        });
    }

    /// <summary>
    /// Simula agendar una cita para una mascota.
    /// </summary>
    public async Task AgendarCitaAsync(string nombreMascota)
    {
        await Task.Run(async () =>
        {
            Console.WriteLine($"  [CITA]       Agendando cita para {nombreMascota}...");
            await Task.Delay(1500); // simula 1.5 segundos
            Console.WriteLine($"  [CITA]       Cita agendada para {nombreMascota}.");
        });
    }

    /// <summary>
    /// Simula enviar una notificación al dueño.
    /// </summary>
    public async Task EnviarNotificacionAsync(string nombreDueno)
    {
        await Task.Run(async () =>
        {
            Console.WriteLine($"  [NOTIF]      Enviando notificación a {nombreDueno}...");
            await Task.Delay(1000); // simula 1 segundo
            Console.WriteLine($"  [NOTIF]      Notificación enviada a {nombreDueno}.");
        });
    }

    // ─────────────────────────────────────────────────────────
    // TASK 3 – Task.WhenAll: espera que TODAS terminen
    // ─────────────────────────────────────────────────────────

    /// <summary>
    /// Ejecuta historial, cita y notificación en paralelo.
    /// Task.WhenAll espera a que TODAS las tareas terminen.
    /// Más rápido que ejecutarlas una por una.
    /// </summary>
    public async Task ProcesarServicioCompletoAsync(
        string nombreMascota, string nombreDueno)
    {
        Console.WriteLine("\n  Iniciando procesos en paralelo (Task.WhenAll)...");

        var inicio = DateTime.Now;

        // Las tres tareas arrancan AL MISMO TIEMPO
        await Task.WhenAll(
            CargarHistorialAsync(nombreMascota),
            AgendarCitaAsync(nombreMascota),
            EnviarNotificacionAsync(nombreDueno)
        );

        var duracion = (DateTime.Now - inicio).TotalSeconds;
        Console.WriteLine($"\n   Todos los procesos completados en {duracion:F1}s");
        Console.WriteLine("    (En serie hubieran tardado ~5.5s, en paralelo ~3s)");
    }

    // ─────────────────────────────────────────────────────────
    // TASK 4 – Task.WhenAny: termina cuando LA PRIMERA acabe
    // ─────────────────────────────────────────────────────────

    /// <summary>
    /// Demuestra Task.WhenAny: continúa cuando la primera tarea termine.
    /// Útil cuando solo necesitas el resultado más rápido.
    /// </summary>
    public async Task DemoWhenAnyAsync()
    {
        Console.WriteLine("\n  Iniciando tareas con Task.WhenAny...");
        Console.WriteLine("  Se continuará cuando la PRIMERA tarea termine.\n");

        // Tres tareas con tiempos diferentes
        var tareaRapida  = SimularTareaAsync("Tarea Rápida",  1000);
        var tareaNormal  = SimularTareaAsync("Tarea Normal",  2500);
        var tareaLenta   = SimularTareaAsync("Tarea Lenta",   4000);

        // WhenAny retorna la primera que termine
        Task primera = await Task.WhenAny(tareaRapida, tareaNormal, tareaLenta);

        Console.WriteLine("\n   Una tarea terminó — WhenAny continúa.");
        Console.WriteLine("    Las demás siguen en segundo plano.");

        // Esperar las restantes para que no queden huérfanas
        await Task.WhenAll(tareaRapida, tareaNormal, tareaLenta);
        Console.WriteLine("   Todas las tareas completadas.");
    }

    // ─────────────────────────────────────────────────────────
    // TASK 4 – Registrar varias mascotas en paralelo
    // ─────────────────────────────────────────────────────────

    /// <summary>
    /// Registra varias mascotas al mismo tiempo.
    /// Muestra cuando todas han finalizado.
    /// </summary>
    public async Task RegistrarMascotasEnParaleloAsync(List<string> nombresMascotas)
    {
        Console.WriteLine($"\n  Registrando {nombresMascotas.Count} mascotas en paralelo...\n");

        var inicio = DateTime.Now;

        // Crear una tarea por cada mascota
        var tareas = nombresMascotas
            .Select(nombre => RegistrarMascotaAsync(nombre))
            .ToList();

        // Esperar que TODAS terminen
        await Task.WhenAll(tareas);

        var duracion = (DateTime.Now - inicio).TotalSeconds;
        Console.WriteLine($"\n   Todas las mascotas registradas en {duracion:F1}s");
    }

    /// <summary>
    /// Simula el registro individual de una mascota.
    /// </summary>
    // BUENA PRÁCTICA (TASK 5): nombre descriptivo terminado en Async
    public async Task RegistrarMascotaAsync(string nombreMascota)
    {
        // Tiempo aleatorio entre 1 y 3 segundos para simular
        // que cada registro tarda diferente (más realista)
        int delay = new Random().Next(1000, 3000);
        Console.WriteLine($"  -> Registrando {nombreMascota} (tardará {delay/1000.0:F1}s)...");
        await Task.Delay(delay);
        Console.WriteLine($"   {nombreMascota} registrada.");
    }

    // ─────────────────────────────────────────────────────────
    // HELPER INTERNO
    // ─────────────────────────────────────────────────────────

    /// <summary>
    /// Simula una tarea genérica con un tiempo definido.
    /// Usado para demostrar WhenAny.
    /// </summary>
    private async Task SimularTareaAsync(string nombre, int milisegundos)
    {
        Console.WriteLine($"  -> {nombre} iniciada ({milisegundos/1000.0:F1}s)...");
        await Task.Delay(milisegundos);
        Console.WriteLine($"   {nombre} completada.");
    }
}