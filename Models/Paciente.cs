// ============================================================
// Models/Paciente.cs  –  MODIFICADO en S4
// Cambios respecto al S3:
//   + Implementa INotificable (TASK 3)
//   + Demuestra uso de múltiples interfaces en una clase
//
// DECISIÓN DE DISEÑO:
// Paciente implementa IRegistrable y INotificable.
// Dos contratos distintos, una sola clase.
// Esto es posible porque las interfaces representan
// capacidades independientes ("puede registrarse" y
// "puede recibir notificaciones"), no jerarquías.
// ============================================================

using VeterinariaM5S5.Interfaces;

namespace VeterinariaM5S5.Models;

/// <summary>
/// Representa al dueño registrado en la clínica.
/// Implementa IRegistrable (S3) e INotificable (S4).
/// </summary>
public class Paciente : IRegistrable, INotificable
{
    // ── Atributos privados (encapsulación) ─────────────────────
    private int    _id;
    private string _nombre;
    private int    _edad;
    private string _direccion;
    private string _telefono;

    // ── Propiedades ────────────────────────────────────────────
    public int Id
    {
        get => _id;
        private set => _id = value;
    }

    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre no puede estar vacío.");
            _nombre = value;
        }
    }

    public int Edad
    {
        get => _edad;
        set
        {
            if (value < 0 || value > 130)
                throw new ArgumentException("Edad fuera de rango.");
            _edad = value;
        }
    }

    public string Direccion
    {
        get => _direccion;
        set => _direccion = string.IsNullOrWhiteSpace(value) ? "Sin dirección" : value;
    }

    /// <summary>Dato sensible: setter privado.</summary>
    public string Telefono
    {
        get => _telefono;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El teléfono no puede estar vacío.");
            _telefono = value;
        }
    }

    public List<Mascota> Mascotas { get; private set; }

    // ── Constructor ────────────────────────────────────────────
    public Paciente(int id, string nombre, int edad, string direccion, string telefono)
    {
        _nombre    = string.Empty;
        _direccion = string.Empty;
        _telefono  = string.Empty;
        Id         = id;
        Nombre     = nombre;
        Edad       = edad;
        Direccion  = direccion;
        Telefono   = telefono;
        Mascotas   = new List<Mascota>();
    }

    // ── Gestión de mascotas ────────────────────────────────────
    public void AgregarMascota(Mascota mascota)
    {
        if (mascota is null) throw new ArgumentNullException(nameof(mascota));
        mascota.NombreDueno = Nombre;
        Mascotas.Add(mascota);
    }

    public bool EliminarMascota(string nombreMascota) =>
        Mascotas.RemoveAll(m =>
            m.Nombre.Equals(nombreMascota, StringComparison.OrdinalIgnoreCase)) > 0;

    public void ActualizarTelefono(string nuevoTelefono) =>
        Telefono = nuevoTelefono;

    public void MostrarInformacion()
    {
        Console.WriteLine($"  Id        : {Id}");
        Console.WriteLine($"  Nombre    : {Nombre}");
        Console.WriteLine($"  Edad      : {Edad} años");
        Console.WriteLine($"  Dirección : {Direccion}");
        Console.WriteLine($"  Teléfono  : {Telefono}");
        Console.WriteLine($"  Mascotas  : {Mascotas.Count}");
        foreach (var m in Mascotas)
            Console.WriteLine($" {m}");
    }

    // ── IRegistrable (S3) ──────────────────────────────────────
    public void Registrar()
    {
        Console.WriteLine($" Paciente registrado → [{Id}] {Nombre} " +
                          $"| Tel: {Telefono} | Mascotas: {Mascotas.Count}");
    }

    // ── INotificable (S4 – TASK 3) ─────────────────────────────

    /// <summary>
    /// Implementación de INotificable.
    /// Simula el envío de un recordatorio de cita al paciente.
    /// En un sistema real se enviaría un SMS o email.
    /// </summary>
    public void EnviarNotificacion(string mensaje)
    {
        Console.WriteLine($"Notificación para {Nombre} ({Telefono}):");
        Console.WriteLine($"{mensaje}");
    }

    public override string ToString() =>
        $"[{Id}] {Nombre} ({Edad} años) | Tel: {Telefono} | Mascotas: {Mascotas.Count}";
}