// ============================================================
// Logging/Logger.cs  –  TASK 6
// Sistema básico de registro de errores y eventos.
//
// EN UN ENTORNO REAL:
// Este logger básico se reemplazaría por una librería
// como Serilog o NLog. Pero el concepto es el mismo:
// registrar qué pasó, cuándo y por qué, para que el
// equipo de soporte pueda diagnosticar problemas sin
// necesidad de reproducirlos manualmente.
//
// El archivo de log permite:
//   - Rastrear errores en producción
//   - Identificar patrones de fallos
//   - Dar soporte técnico sin acceso al código
// ============================================================

namespace VeterinariaM5S5.Logging;

/// <summary>
/// Registra eventos y errores del sistema en consola
/// y opcionalmente en un archivo de texto.
/// </summary>
public static class Logger
{
    // Ruta del archivo de log — se crea junto al ejecutable
    private static readonly string _rutaLog =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "clinica_log.txt");

    // ── Niveles de log ─────────────────────────────────────────

    /// <summary>Registra un mensaje informativo.</summary>
    public static void Info(string mensaje) =>
        Registrar("INFO ", mensaje, ConsoleColor.Cyan);

    /// <summary>Registra una advertencia.</summary>
    public static void Advertencia(string mensaje) =>
        Registrar("WARN ", mensaje, ConsoleColor.Yellow);

    /// <summary>Registra un error con su excepción.</summary>
    public static void Error(string mensaje, Exception? ex = null)
    {
        Registrar("ERROR", mensaje, ConsoleColor.Red);
        if (ex is not null)
            Registrar("ERROR", $"Detalle: {ex.Message}", ConsoleColor.Red);
    }

    // ── Método central ─────────────────────────────────────────

    private static void Registrar(string nivel, string mensaje, ConsoleColor color)
    {
        // Formato: [2025-01-15 10:30:45] [ERROR] mensaje
        string linea = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{nivel}] {mensaje}";

        // Mostrar en consola con color según nivel
        Console.ForegroundColor = color;
        Console.WriteLine(linea);
        Console.ResetColor();

        // Guardar en archivo — útil para soporte técnico
        try
        {
            File.AppendAllText(_rutaLog, linea + Environment.NewLine);
        }
        catch
        {
            // Si el archivo no se puede escribir, no interrumpir
            // la ejecución del sistema — el log es secundario
        }
    }

    /// <summary>
    /// Muestra las últimas N líneas del archivo de log.
    /// </summary>
    public static void MostrarUltimas(int cantidad = 10)
    {
        if (!File.Exists(_rutaLog))
        {
            Console.WriteLine("No hay registros de log todavía.");
            return;
        }

        string[] lineas = File.ReadAllLines(_rutaLog);
        int desde = Math.Max(0, lineas.Length - cantidad);

        Console.WriteLine($"\n  Últimas {cantidad} entradas del log:");
        Console.WriteLine(new string('─', 56));
        foreach (string linea in lineas[desde..])
            Console.WriteLine($"  {linea}");
    }
}