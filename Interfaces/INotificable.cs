// ============================================================
// Interfaces/INotificable.cs  –  TASK 3
// Interfaz para clases que pueden enviar notificaciones.
//
// DECISIÓN DE DISEÑO:
// Paciente implementa tanto IRegistrable como INotificable.
// Esto demuestra que una clase puede cumplir varios contratos
// al mismo tiempo sin necesidad de herencia múltiple.
//
// Ejemplo de uso múltiple en Paciente:
//   public class Paciente : IRegistrable, INotificable
// ============================================================

namespace VeterinariaM5S5.Interfaces;

/// <summary>
/// Contrato para entidades que pueden recibir
/// o enviar notificaciones dentro del sistema.
/// </summary>
public interface INotificable
{
    /// <summary>
    /// Simula el envío de una notificación o recordatorio.
    /// </summary>
    void EnviarNotificacion(string mensaje);
}   