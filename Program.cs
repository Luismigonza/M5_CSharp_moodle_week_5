// ============================================================
// Program.cs  –  Historia de usuario M5.3S5
// Programación asíncrona y convenciones de codificación
// .NET 9  |  Rider
//
// CONVENCIONES APLICADAS (TASK 6):
//   - PascalCase: clases, métodos, propiedades
//   - camelCase:  variables locales y parámetros
//   - Métodos asíncronos terminan en "Async"
//   - Comentarios en bloques lógicos
//   - Sangría consistente de 4 espacios
// ============================================================

// BUENA PRÁCTICA (TASK 5):
// Program.cs es async para poder usar await en el nivel superior.
// Esto evita usar .Wait() o .Result que bloquean el hilo principal.

using VeterinariaM5S5.AsyncServices;
using VeterinariaM5S5.Logging;
using VeterinariaM5S5.Models;

// ─────────────────────────────────────────────────────────────
// DATOS INICIALES
// ─────────────────────────────────────────────────────────────
// PascalCase para variables de nivel superior importantes
List<Paciente> pacientes = new();

var p1 = new Paciente(1, "Ana López",     34, "Calle 10 #45-20",    "3001234567");
p1.AgregarMascota(new Mascota("Rocky",  "Perro", "Labrador",    5, p1.Nombre));
p1.AgregarMascota(new Mascota("Toby",   "Perro", "Poodle",      2, p1.Nombre));

var p2 = new Paciente(2, "Carlos Ruiz",  27, "Carrera 8 #12-34",   "3109876543");
p2.AgregarMascota(new Mascota("Michi",  "Gato",  "Siamés",      3, p2.Nombre));

var p3 = new Paciente(3, "María Torres", 45, "Av. El Poblado #78", "3205551234");
p3.AgregarMascota(new Mascota("Piolín", "Ave",   "Sin definir", 1, p3.Nombre));

pacientes.AddRange([p1, p2, p3]);

// Instancia del servicio asíncrono
var servicioAsync = new ClinicaAsyncService();

Logger.Info("Sistema S5 iniciado correctamente.");

// ─────────────────────────────────────────────────────────────
// HELPERS
// ─────────────────────────────────────────────────────────────
void Doble() => Console.WriteLine(new string('═', 58));
void Linea() => Console.WriteLine(new string('─', 58));

void Header(string titulo)
{
    Console.Clear();
    Doble();
    Console.WriteLine($"CLÍNICA VETERINARIA S5  │  {titulo}");
    Doble();
    Console.WriteLine();
}

void Pausa()
{
    Console.WriteLine();
    Console.Write("  Presione ENTER para continuar...");
    Console.ReadLine();
}

// camelCase para parámetros (TASK 6)
string Leer(string etiqueta)
{
    Console.Write($"  {etiqueta}: ");
    return Console.ReadLine() ?? string.Empty;
}

int LeerInt(string etiqueta)
{
    while (true)
    {
        try
        {
            Console.Write($"  {etiqueta}: ");
            return int.Parse(Console.ReadLine() ?? string.Empty);
        }
        catch (FormatException)
        {
            Console.WriteLine("Ingrese un número válido.");
        }
    }
}

// ─────────────────────────────────────────────────────────────
// OPCIONES DEL MENÚ ASYNC
// ─────────────────────────────────────────────────────────────

// ── TASK 2: Registro asíncrono de paciente ────────────────────
// BUENA PRÁCTICA: método local async Task en lugar de async void
async Task DemoRegistrarPacienteAsync()
{
    Header("REGISTRO ASÍNCRONO  –  TASK 2");
    Console.WriteLine("  Diferencia síncrono vs asíncrono:");
    Console.WriteLine("  Síncrono  -> el programa se detiene y espera");
    Console.WriteLine("  Asíncrono -> el programa puede seguir mientras espera\n");
    Linea();

    string nombre = Leer("Nombre del paciente a registrar");

    Console.WriteLine("\n  [Antes del await] — el hilo sigue libre");

    // await libera el hilo — NO bloquea la aplicación
    await servicioAsync.RegistrarPacienteAsync(nombre);

    Console.WriteLine("  [Después del await] — continuamos cuando terminó");
    Logger.Info($"Registro asíncrono completado: {nombre}");
    Pausa();
}

// ── TASK 3: Procesos en paralelo con Task.WhenAll ─────────────
async Task DemoWhenAllAsync()
{
    Header("TASK.WHENALL  –  TASK 3");
    Console.WriteLine("  Task.WhenAll ejecuta todas las tareas AL MISMO TIEMPO.");
    Console.WriteLine("  Continúa solo cuando TODAS han terminado.\n");
    Linea();

    string nombreMascota = Leer("Nombre de la mascota");
    string nombreDueno   = Leer("Nombre del dueño");

    Console.WriteLine();
    await servicioAsync.ProcesarServicioCompletoAsync(nombreMascota, nombreDueno);

    Logger.Info("Proceso completo con WhenAll finalizado.");
    Pausa();
}

// ── TASK 4: Demo Task.WhenAny ─────────────────────────────────
async Task DemoWhenAnyAsync()
{
    Header("TASK.WHENANY  –  TASK 4");
    Console.WriteLine("  Task.WhenAny continúa cuando LA PRIMERA tarea termina.");
    Console.WriteLine("  Útil cuando necesitas el resultado más rápido disponible.");
    Console.WriteLine("  Compara con WhenAll que espera a TODAS.\n");
    Linea();

    await servicioAsync.DemoWhenAnyAsync();

    Logger.Info("Demo WhenAny finalizado.");
    Pausa();
}

// ── TASK 4: Registrar varias mascotas en paralelo ─────────────
async Task DemoMascotasParaleloAsync()
{
    Header("MASCOTAS EN PARALELO  –  TASK 4");
    Console.WriteLine("  Varias mascotas se registran al mismo tiempo.");
    Console.WriteLine("  Cada una tarda un tiempo diferente.\n");
    Linea();

    // Lista de mascotas a registrar en paralelo
    // camelCase para variables locales (TASK 6)
    var nombresMascotas = new List<string>
    {
        "Rocky", "Michi", "Toby", "Piolín", "Nieve"
    };

    await servicioAsync.RegistrarMascotasEnParaleloAsync(nombresMascotas);

    Logger.Info("Registro paralelo de mascotas completado.");
    Pausa();
}

// ── TASK 5: Demo de malas prácticas vs buenas prácticas ───────
async Task DemoBuenasPracticasAsync()
{
    Header("BUENAS PRÁCTICAS ASYNC  –  TASK 5");

    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("   MALA PRÁCTICA — bloquea el hilo principal:");
    Console.ResetColor();
    Console.WriteLine("     servicioAsync.RegistrarPacienteAsync(nombre).Wait()");
    Console.WriteLine("     servicioAsync.RegistrarPacienteAsync(nombre).Result");
    Console.WriteLine("     -> Pueden causar deadlocks en aplicaciones reales\n");

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("   BUENA PRÁCTICA — libera el hilo:");
    Console.ResetColor();
    Console.WriteLine("     await servicioAsync.RegistrarPacienteAsync(nombre)");
    Console.WriteLine("     -> El hilo queda libre mientras espera\n");

    Console.WriteLine("   NOMBRES CORRECTOS:");
    Console.WriteLine("     RegistrarPacienteAsync()  -> describe qué hace + termina en Async");
    Console.WriteLine("     ObtenerDatosAsync()       -> claro y descriptivo");
    Console.WriteLine("     CargarHistorialAsync()    -> se entiende sin comentario\n");

    Console.WriteLine("   CUÁNDO USAR ASYNC:");
    Console.WriteLine("     - Llamadas a base de datos");
    Console.WriteLine("     - Peticiones HTTP a APIs");
    Console.WriteLine("     - Lectura/escritura de archivos");
    Console.WriteLine("     - Envío de emails o notificaciones\n");

    Console.WriteLine("  Ejecutando demo con buena práctica...\n");
    await servicioAsync.RegistrarPacienteAsync("Paciente Demo");

    Logger.Info("Demo buenas prácticas completado.");
    Pausa();
}

// ─────────────────────────────────────────────────────────────
// MENÚ PRINCIPAL
// ─────────────────────────────────────────────────────────────
bool ejecutando = true;
while (ejecutando)
{
    Header("MENÚ PRINCIPAL");
    Console.WriteLine("  ── Programación Asíncrona ─────────────────────────");
    Console.WriteLine("  1. Registro asíncrono de paciente     (TASK 2)");
    Console.WriteLine("  2. Procesos en paralelo - WhenAll     (TASK 3)");
    Console.WriteLine("  3. Demo WhenAny vs WhenAll            (TASK 4)");
    Console.WriteLine("  4. Registrar mascotas en paralelo     (TASK 4)");
    Console.WriteLine("  5. Buenas prácticas async             (TASK 5)");
    Console.WriteLine();
    Console.WriteLine("  0. Salir");
    Console.WriteLine();

    // await en el switch — posible porque Program.cs es async (TASK 5)
    switch (Leer("Opción"))
    {
        case "1": await DemoRegistrarPacienteAsync();  break;
        case "2": await DemoWhenAllAsync();            break;
        case "3": await DemoWhenAnyAsync();            break;
        case "4": await DemoMascotasParaleloAsync();   break;
        case "5": await DemoBuenasPracticasAsync();    break;
        case "0": ejecutando = false;                  break;
        default:
            Console.WriteLine("Opción no válida.");
            Pausa();
            break;
    }
}

Logger.Info("Sistema cerrado correctamente.");
Console.Clear();
Console.WriteLine("Hasta pronto");