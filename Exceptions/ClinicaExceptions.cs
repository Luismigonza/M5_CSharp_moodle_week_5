// ============================================================
// Exceptions/ClinicaExceptions.cs  –  TASK 5
// Excepciones personalizadas del dominio de la clínica.
//
// BUENA PRÁCTICA:
// Las excepciones personalizadas representan errores
// específicos del negocio, no errores técnicos genéricos.
// Esto hace que el código sea más expresivo y fácil
// de mantener. Nunca se silencian — siempre muestran
// un mensaje claro al usuario.
// ============================================================

namespace VeterinariaM5S5.Exceptions;

/// <summary>
/// Se lanza cuando se busca una mascota que no existe
/// en el sistema de la clínica.
/// </summary>
public class MascotaNoEncontradaException : Exception
{
    public string NombreMascota { get; }

    public MascotaNoEncontradaException(string nombreMascota)
        : base($"La mascota '{nombreMascota}' no fue encontrada en el sistema.")
    {
        NombreMascota = nombreMascota;
    }

    public MascotaNoEncontradaException(string nombreMascota, Exception inner)
        : base($"La mascota '{nombreMascota}' no fue encontrada en el sistema.", inner)
    {
        NombreMascota = nombreMascota;
    }
}

/// <summary>
/// Se lanza cuando se busca un paciente que no existe
/// en el sistema de la clínica.
/// </summary>
public class PacienteNoEncontradoException : Exception
{
    public int IdPaciente { get; }

    public PacienteNoEncontradoException(int idPaciente)
        : base($"El paciente con Id '{idPaciente}' no fue encontrado en el sistema.")
    {
        IdPaciente = idPaciente;
    }

    public PacienteNoEncontradoException(int idPaciente, Exception inner)
        : base($"El paciente con Id '{idPaciente}' no fue encontrado en el sistema.", inner)
    {
        IdPaciente = idPaciente;
    }
}

/// <summary>
/// Se lanza cuando se intenta realizar una operación
/// sobre un paciente que no tiene mascotas registradas.
/// </summary>
public class SinMascotasException : Exception
{
    public string NombrePaciente { get; }

    public SinMascotasException(string nombrePaciente)
        : base($"El paciente '{nombrePaciente}' no tiene mascotas registradas.")
    {
        NombrePaciente = nombrePaciente;
    }
}