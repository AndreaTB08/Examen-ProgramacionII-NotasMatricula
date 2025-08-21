using System;
using System.Collections.Generic;

public class Matricula : ICalculoNota
{
    public Alumno Alumno { get; set; }
    public Asignatura Asignatura { get; set; }
    public List<double> NotasParciales { get; set; }

    public Matricula(Alumno alumno, Asignatura asignatura)
    {
        Alumno = alumno;
        Asignatura = asignatura;
        NotasParciales = new List<double>();
    }

    // Implementación de la interfaz (suma la lista)
    public double CalcularNotaFinal()
    {
        double suma = 0;
        foreach (var n in NotasParciales) suma += n;
        return Math.Round(suma, 2);
    }

    // Sobrecarga (recibe 3 parámetros)
    public double CalcularNotaFinal(double n1, double n2, double n3)
    {
        return Math.Round(n1 + n2 + n3, 2);
    }

    // Mensaje según rangos
    public string ObtenerMensajeNota(double notaFinal)
    {
        double nf = Math.Round(notaFinal, 2);
        if (nf < 0 || nf > 100) return "Nota inválida";
        if (nf <= 59) return "Reprobado";
        if (nf <= 79) return "Bueno";
        if (nf <= 89) return "Muy Bueno";
        return "Sobresaliente";
    }

    // Validaciones con throw: ≤ 30 y ≤ 40 permitidos
    public void ValidarNotas(double n1, double n2, double n3)
    {
        const double EPS = 1e-9;
        double suma12 = Math.Round(n1 + n2, 4);

        if (suma12 > 30.0 + EPS)
            throw new ArgumentException("La suma de n1 y n2 no puede ser mayor a 30.");

        if (n3 > 40.0 + EPS)
            throw new ArgumentException("La tercera nota (n3) no puede ser mayor a 40.");
    }
}