// ============================================================
// Services/ServicioVeterinario.cs  –  MODIFICADO en S4
// Cambios respecto al S3:
//   + Cada subclase implementa IAtendible (TASK 2)
//
// DECISIÓN DE DISEÑO:
// Las subclases implementan tanto IAtendible como
// heredan de ServicioVeterinario. Esto permite tratarlas
// como IAtendible cuando no importa el tipo específico,
// y como ServicioVeterinario cuando se necesita
// la jerarquía completa.
// ============================================================

using VeterinariaM5S5.Interfaces;
using VeterinariaM5S5.Models;

namespace VeterinariaM5S5.Services;

// ─────────────────────────────────────────────────────────────
// CLASE ABSTRACTA BASE — sin cambios respecto al S3
// ─────────────────────────────────────────────────────────────
public abstract class ServicioVeterinario
{
    private string _nombreServicio;

    public string NombreServicio
    {
        get => _nombreServicio;
        protected set => _nombreServicio =
            string.IsNullOrWhiteSpace(value) ? "Servicio sin nombre" : value;
    }

    protected ServicioVeterinario(string nombreServicio)
    {
        _nombreServicio = string.Empty;
        NombreServicio  = nombreServicio;
    }

    public abstract void Atender(Mascota mascota);

    protected virtual void ImprimirEncabezado(Mascota mascota)
    {
        Console.WriteLine(new string('─', 50));
        Console.WriteLine($"  Servicio : {NombreServicio}");
        Console.WriteLine($"  Mascota  : {mascota.Nombre} ({mascota.Especie})");
        Console.WriteLine($"  Dueño    : {mascota.NombreDueno}");
    }
}

// ─────────────────────────────────────────────────────────────
// SUBCLASES — ahora también implementan IAtendible (TASK 2)
//
// DECISIÓN DE DISEÑO:
// IAtendible.Atender() llama internamente a
// Atender(mascota) con una mascota por defecto para
// demostrar la interfaz. En un sistema real se
// inyectaría la mascota de otra forma.
// ─────────────────────────────────────────────────────────────

/// <summary>
/// Consulta general. Hereda ServicioVeterinario
/// e implementa IAtendible.
/// </summary>
public class ConsultaGeneral : ServicioVeterinario, IAtendible
{
    public ConsultaGeneral() : base("Consulta General") { }

    // Método original del S3 — recibe mascota explícita
    public override void Atender(Mascota mascota)
    {
        ImprimirEncabezado(mascota);
        Console.WriteLine("Realizando examen físico completo...");
        Console.WriteLine("Revisando peso, temperatura y reflejos.");
        Console.WriteLine($"La mascota emite: {mascota.EmitirSonido()}");
        Console.WriteLine("Consulta general completada.");
    }

    // IAtendible.Atender() — sin parámetros, contrato de interfaz
    public void Atender()
    {
        Console.WriteLine($"  [{NombreServicio}] Iniciando atención...");
        Console.WriteLine("Examen físico en curso.");
        Console.WriteLine("Consulta completada vía IAtendible.");
    }
}

/// <summary>
/// Vacunación. Hereda ServicioVeterinario
/// e implementa IAtendible.
/// </summary>
public class Vacunacion : ServicioVeterinario, IAtendible
{
    public string TipoVacuna { get; private set; }

    public Vacunacion(string tipoVacuna = "Polivalente")
        : base("Vacunación")
    {
        TipoVacuna = tipoVacuna;
    }

    public override void Atender(Mascota mascota)
    {
        ImprimirEncabezado(mascota);
        Console.WriteLine($"Preparando vacuna: {TipoVacuna}");
        Console.WriteLine($"Aplicando dosis según especie: {mascota.Especie}");
        Console.WriteLine(" Vacunación completada. Próxima dosis en 12 meses.");
    }

    public void Atender()
    {
        Console.WriteLine($"  [{NombreServicio}] Aplicando vacuna: {TipoVacuna}");
        Console.WriteLine(" Vacunación completada vía IAtendible.");
    }
}

/// <summary>
/// Urgencias. Hereda ServicioVeterinario
/// e implementa IAtendible.
/// </summary>
public class Urgencias : ServicioVeterinario, IAtendible
{
    public string MotivoUrgencia { get; private set; }

    public Urgencias(string motivo) : base("Urgencias")
    {
        MotivoUrgencia = motivo;
    }

    public override void Atender(Mascota mascota)
    {
        ImprimirEncabezado(mascota);
        Console.WriteLine($"URGENCIA: {MotivoUrgencia}");
        Console.WriteLine($"Estabilizando: {mascota.Nombre}");
        Console.WriteLine("Urgencia atendida. Bajo observación.");
    }

    public void Atender()
    {
        Console.WriteLine($"  [{NombreServicio}] {MotivoUrgencia}");
        Console.WriteLine(" Urgencia atendida vía IAtendible.");
    }
}