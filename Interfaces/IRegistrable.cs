// ============================================================
// Interfaces/IRegistrable.cs  –  TASK 6
// Interfaz que obliga a cualquier entidad registrable
// del sistema a implementar el método Registrar().
// ============================================================

namespace VeterinariaM5S5.Interfaces;

/// <summary>
/// Contrato que deben cumplir todas las entidades que
/// pueden ser registradas en el sistema de la clínica.
/// </summary>
public interface IRegistrable
{
    /// <summary>
    /// Registra la entidad en el sistema e imprime
    /// un mensaje de confirmación en consola.
    /// </summary>
    void Registrar();
}