using System;

class PromediosEscuela
{
    static void Main()
    {
        // Declaramos una matriz de 4 filas (estudiantes) y 3 columnas (asignaturas)
        double[,] notas = new double[4, 3];

        Console.WriteLine("Ingrese las calificaciones (4 estudiantes, 3 asignaturas)");

        // Ciclo para ingresar las calificaciones en la matriz
        for (int i = 0; i < 4; i++) // Recorre estudiantes (filas)
        {
            for (int j = 0; j < 3; j++) // Recorre asignaturas (columnas)
            {
                Console.Write($"Estudiante {i + 1}, Asignatura {j + 1}: ");
                notas[i, j] = double.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("\nPromedio por estudiante:");

        // Calcular promedio por estudiante (por filas)
        for (int i = 0; i < 4; i++)
        {
            double suma = 0;

            // Sumamos las 3 calificaciones del estudiante i
            for (int j = 0; j < 3; j++)
            {
                suma += notas[i, j];
            }

            // Calculamos y mostramos el promedio del estudiante
            double promedioEstudiante = suma / 3;
            Console.WriteLine($"Estudiante {i + 1}: {promedioEstudiante}");
        }

        Console.WriteLine("\nPromedio por asignatura:");

        // Calcular promedio por asignatura (por columnas)
        for (int j = 0; j < 3; j++)
        {
            double suma = 0;

            // Sumamos las calificaciones de los 4 estudiantes en la asignatura j
            for (int i = 0; i < 4; i++)
            {
                suma += notas[i, j];
            }

            // Calculamos y mostramos el promedio de la asignatura
            double promedioAsignatura = suma / 4;
            Console.WriteLine($"Asignatura {j + 1}: {promedioAsignatura}");
        }
    }
}
