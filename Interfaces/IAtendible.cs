// ============================================================
// Interfaces/IAtendible.cs  –  TASK 2
// Interfaz para clases que ejecutan atención veterinaria.
//
// DECISIÓN DE DISEÑO:
// Se usa interfaz y no clase abstracta porque la relación
// es "puede atender" y no "es un tipo de servicio".
// Esto permite que cualquier clase pueda implementar
// IAtendible sin necesidad de heredar de ServicioVeterinario.
//
// Diferencia clave:
//   Clase abstracta  -> relación "es un"
//   Interfaz         -> relación "puede hacer"
// ============================================================

namespace VeterinariaM5S5.Interfaces;

/// <summary>
/// Contrato que deben cumplir todas las clases
/// que ejecutan una atención dentro de la clínica.
/// </summary>
public interface IAtendible
{
    /// <summary>
    /// Ejecuta la atención correspondiente.
    /// Cada clase define cómo la lleva a cabo.
    /// </summary>
    void Atender();
}