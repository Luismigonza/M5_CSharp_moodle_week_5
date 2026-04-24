// ============================================================
// Models/Mascota.cs  –  TASK 2, 4, 5, 6
// Hereda de Animal y agrega atributos propios.
// Implementa IRegistrable.
// Sobrescribe EmitirSonido() para polimorfismo.
// ============================================================

using VeterinariaM5S5.Interfaces;

namespace VeterinariaM5S5.Models;

/// <summary>
/// Representa una mascota registrada en la clínica.
/// Hereda de <see cref="Animal"/> y añade raza y referencia al dueño.
/// Implementa <see cref="IRegistrable"/> para poder ser registrada.
/// </summary>
public class Mascota : Animal, IRegistrable
{
    // ── Atributos privados propios de Mascota (TASK 4) ─────────
    private string _raza;
    private string _nombreDueno;

    // ── Propiedades públicas ────────────────────────────────────

    /// <summary>Raza de la mascota ("Sin definir" si se desconoce).</summary>
    public string Raza
    {
        get => _raza;
        set => _raza = string.IsNullOrWhiteSpace(value) ? "Sin definir" : value;
    }

    /// <summary>Nombre del dueño al que pertenece esta mascota.</summary>
    public string NombreDueno
    {
        get => _nombreDueno;
        set => _nombreDueno = string.IsNullOrWhiteSpace(value) ? "Desconocido" : value;
    }

    // ── Constructor (TASK 2) ────────────────────────────────────

    /// <summary>
    /// Crea una instancia de Mascota inicializando todos sus datos.
    /// Llama al constructor de la clase base Animal con base().
    /// </summary>
    public Mascota(string nombre, string especie, string raza, int edad, string nombreDueno)
        : base(nombre, edad, especie)   // llama al constructor de Animal
    {
        _raza       = string.Empty;
        _nombreDueno = string.Empty;
        Raza        = raza;
        NombreDueno = nombreDueno;
    }

    // ── Polimorfismo: override de EmitirSonido() (TASK 5) ──────

    /// <summary>
    /// Retorna el sonido característico según la especie.
    /// Sobrescribe el método virtual de <see cref="Animal"/>.
    /// </summary>
    public override string EmitirSonido() => Especie.ToLower() switch
    {
        "perro"  => "¡Guau guau!",
        "gato"   => "¡Miau miau!",
        "ave"    => "¡Pío pío!",
        "conejo" => "¡Squeak!",
        "hamster"=> "¡Squeak squeak!",
        _        => "¡..."          // especie desconocida
    };

    // ── Override de MostrarInformacion() (TASK 2) ──────────────

    /// <summary>
    /// Muestra todos los atributos de la mascota en consola.
    /// Extiende el método base con los datos propios.
    /// </summary>
    public override void MostrarInformacion()
    {
        base.MostrarInformacion();           // reutiliza lógica de Animal
        Console.WriteLine($"  Raza    : {Raza}");
        Console.WriteLine($"  Dueño   : {NombreDueno}");
        Console.WriteLine($"  Sonido  : {EmitirSonido()}");
    }

    // ── IRegistrable (TASK 6) ───────────────────────────────────

    /// <summary>
    /// Implementación del contrato IRegistrable.
    /// Confirma el registro de la mascota en el sistema.
    /// </summary>
    public void Registrar()
    {
        Console.WriteLine($"  Mascota registrada → {Nombre} ({Especie}) " +
                          $"| Dueño: {NombreDueno}");
    }

    public override string ToString() =>
        $"{Nombre} ({Especie} – {Raza}) | Dueño: {NombreDueno}";
}