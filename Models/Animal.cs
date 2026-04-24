// ============================================================
// Models/Animal.cs  –  TASK 5
// Clase base abstracta que representa a cualquier animal
// dentro del sistema de la clínica veterinaria.
// Aplica herencia: Mascota hereda de Animal.
// ============================================================

namespace VeterinariaM5S5.Models;

/// <summary>
/// Clase base abstracta con atributos y comportamientos
/// comunes a todos los animales del sistema.
/// Los atributos son private y se exponen con propiedades (TASK 4).
/// </summary>
public abstract class Animal
{
    // ── Atributos privados (encapsulación – TASK 4) ────────────
    private string _nombre;
    private int    _edad;
    private string _especie;

    // ── Propiedades públicas con get/set ───────────────────────

    /// <summary>Nombre del animal.</summary>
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

    /// <summary>Edad del animal en años.</summary>
    public int Edad
    {
        get => _edad;
        set
        {
            if (value < 0)
                throw new ArgumentException("La edad no puede ser negativa.");
            _edad = value;
        }
    }

    /// <summary>Especie del animal (Perro, Gato, Ave…).</summary>
    public string Especie
    {
        get => _especie;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("La especie no puede estar vacía.");
            _especie = value;
        }
    }

    // ── Constructor ────────────────────────────────────────────

    /// <summary>
    /// Inicializa los datos básicos de cualquier animal.
    /// </summary>
    protected Animal(string nombre, int edad, string especie)
    {
        _nombre  = string.Empty;
        _especie = string.Empty;
        Nombre   = nombre;
        Edad     = edad;
        Especie  = especie;
    }

    // ── Método virtual para polimorfismo (TASK 5) ──────────────

    /// <summary>
    /// Sonido que emite el animal.
    /// Cada subclase concreta lo sobrescribe con override.
    /// </summary>
    public virtual string EmitirSonido() => "...";

    /// <summary>
    /// Muestra la información básica del animal en consola.
    /// Puede ser extendido con override en las subclases.
    /// </summary>
    public virtual void MostrarInformacion()
    {
        Console.WriteLine($"  Nombre  : {Nombre}");
        Console.WriteLine($"  Especie : {Especie}");
        Console.WriteLine($"  Edad    : {Edad} año(s)");
    }

    public override string ToString() =>
        $"{Nombre} ({Especie}, {Edad} año(s))";
}