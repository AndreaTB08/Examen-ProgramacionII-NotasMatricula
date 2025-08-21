using System;

class Program
{
    static void Main(string[] args)
    {
        // 1) Ingreso de datos del alumno (como pide el enunciado)
        Console.Write("Nombre del alumno: ");
        string nombreAlumno = Console.ReadLine();

        Console.Write("Número de cuenta: ");
        string numeroCuenta = Console.ReadLine();

        Console.Write("Correo institucional: ");
        string email = Console.ReadLine();

        Alumno alumno = new Alumno(nombreAlumno, numeroCuenta, email);

        // 2) Asignatura Programación II
        Asignatura asignatura = new Asignatura(
            "Programación II",
            "Ing. Ramírez",
            "Lunes y Miércoles 8:00–10:00"
        );

        Matricula matricula = new Matricula(alumno, asignatura);

        try
        {
            // 3) Lectura de tres notas (double.Parse puede lanzar FormatException)
            Console.Write("Ingrese la primera nota (0–30): ");
            double n1 = double.Parse(Console.ReadLine());

            Console.Write("Ingrese la segunda nota (0–30): ");
            double n2 = double.Parse(Console.ReadLine());

            Console.Write("Ingrese la tercera nota (0–40): ");
            double n3 = double.Parse(Console.ReadLine());

            // 4) Validación de reglas (puede lanzar ArgumentException)
            matricula.ValidarNotas(n1, n2, n3);

            // 5) Guardar en la lista y calcular de dos maneras
            matricula.NotasParciales.Clear();
            matricula.NotasParciales.Add(n1);
            matricula.NotasParciales.Add(n2);
            matricula.NotasParciales.Add(n3);

            double notaFinalLista = matricula.CalcularNotaFinal();
            string msgLista = matricula.ObtenerMensajeNota(notaFinalLista);

            double notaFinalParams = matricula.CalcularNotaFinal(n1, n2, n3);
            string msgParams = matricula.ObtenerMensajeNota(notaFinalParams);

            // 6) Resumen impreso
            Console.WriteLine("\n===== RESUMEN =====");
            Console.WriteLine($"Alumno: {alumno.Nombre} | Cuenta: {alumno.NumeroCuenta} | Email: {alumno.Email}");
            Console.WriteLine($"Asignatura: {asignatura.NombreAsignatura} | Docente: {asignatura.NombreDocente} | Horario: {asignatura.Horario}");
            Console.WriteLine($"Notas: n1={n1}, n2={n2}, n3={n3}");
            Console.WriteLine($"\n[Con lista] Nota Final: {notaFinalLista} - {msgLista}");
            Console.WriteLine($"[Con parámetros] Nota Final: {notaFinalParams} - {msgParams}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Debes ingresar números válidos para las notas (ej. 12 o 12.5).");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error en validación: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nPresiona ENTER para salir...");
            Console.ReadLine(); // evita que la consola se cierre de inmediato
        }
    }
}