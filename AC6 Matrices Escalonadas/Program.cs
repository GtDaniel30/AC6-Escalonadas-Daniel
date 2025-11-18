
using System.Runtime.ConstrainedExecution;

internal class Program
{
    private static void Main(string[] args)
    {
        //Cada estudiante ha realizado una cantidad distinta de pruebas durante el trimestre.Cada número representa la nota obtenida en cada prueba.

        int[][] notas = {
        new int[] { 7, 8, 6, 9 },
        new int[] { 5, 6, 7 },
        new int[] { 9, 9 },
        new int[] { 10 }
        };

        int estudiante;
        int sumaestudiante = 0;
        int mediaestudiante = 0;
        int sumageneral = 0;
        int mediagrupo = 0;
        int mejorEstudiante = 0;
        int mejorMedia = 0;


        System.Console.WriteLine("Estudiante ?");
        estudiante = Convert.ToInt32(Console.ReadLine());

        foreach (var nota in notas[estudiante])
        {
            sumaestudiante += nota;
        }
        mediaestudiante = sumaestudiante / notas[estudiante].Length;
        System.Console.WriteLine($"Media del estudiante {estudiante}: {mediaestudiante}");

        for (int i = 0; i < notas.Length; i++)
        {
            
            for (int j = 0; j < notas[i].Length; j++)
            {
                sumageneral += notas[i][j];
                mediagrupo++;
            }
        }

        for (int i = 0; i < notas.Length; i++)
        {
            int suma = 0;
            foreach (int nota in notas[i])
                suma += nota;

            int media = suma / notas[i].Length;

            if (media > mejorMedia)
            {
                mejorMedia = media;
                mejorEstudiante = i;
            }
        }

        System.Console.WriteLine($"Media de del grupo: {sumageneral/mediagrupo}");
        Console.WriteLine($"El estudiante con mejor nota media es el Estudiante {mejorEstudiante} con una media de {mejorMedia}.");

        // Una fábrica controla su producción diaria en diferentes líneas, pero no todas fabrican el mismo número de piezas por día.

        // int[][] produccion = {
        //        new int[] { 12, 15, 10, 9 },
        //        new int[] { 20, 18, 22 },
        //        new int[] { 10, 11 },
        //        new int[] { 25 , 32, 33, 33}
        // };
        // int lineaproductiva = 0;
        // int maxproduccion = 0;
        // int total = 0;
        // int totaltot = 0;

        // for (int i = 0; i < produccion.Length; i++)
        // {
        //     System.Console.WriteLine($"Produccion {i}:");
        //     total = 0;
        //     for (int j = 0; j < produccion[i].Length; j++)
        //     {
        //         total = total + produccion[i][j];
        //     }
        //     System.Console.WriteLine($"{total} piezas");
        //     totaltot += total;

        //     if (total > maxproduccion)
        //     {
        //         maxproduccion = total;
        //         lineaproductiva = i + 1; 
        //     }


        // }

        // System.Console.WriteLine($"Produccion total: {totaltot}");
        // System.Console.WriteLine($"Linea mas productiva: {lineaproductiva} con {maxproduccion} piezas");


        // Un aparcamiento tiene plantas con distinto número de plazas. Cada posición representa una plaza: 1 indica que está ocupada y 0 que está libre.

        // int[][] parking = {
        // new int[] { 1, 1, 0, 0 },
        // new int[] { 1, 1, 1 },
        // new int[] { 0, 0 },
        // new int[] { 1 }
        // };


        // int plazasLibres = 0;
        // int planta = 0;
        // int coche = 0;

        // System.Console.WriteLine("Parking");
        // for (int i = 0; i < parking.Length; i++)
        // {
        //     for (int j = 0; j < parking[i].Length; j++)
        //     {
        //         if (parking [i][j]== 0)
        //         {
        //             plazasLibres++;
        //         }
        //         System.Console.Write(parking[i][j]);
        //     }
        //     System.Console.WriteLine();
        // }

        // System.Console.WriteLine("Registrar coche o Salida ? (R/S)");
        // string registrar = Console.ReadLine();

        // if (registrar == "R")
        // {
        //     System.Console.WriteLine("Planta?");
        //     planta = Convert.ToInt32(Console.ReadLine());

        //     System.Console.WriteLine("Coche?");
        //     coche = Convert.ToInt32(Console.ReadLine());

        //     parking [planta][coche] = 1;
        // }
        // else if (registrar == "S")
        // {
        //     System.Console.WriteLine("Planta?");
        //     planta = Convert.ToInt32(Console.ReadLine());

        //     System.Console.WriteLine("Coche?");
        //     coche = Convert.ToInt32(Console.ReadLine());

        //     parking[planta][coche] = 0;
        // }

        // for (int i = 0; i < parking.Length; i++)
        // {
        //     for (int j = 0; j < parking[i].Length; j++)
        //     {
        //         if (parking[i][j] == 0)
        //         {
        //             plazasLibres++;
        //         }
        //         System.Console.Write(parking[i][j]);
        //     }
        //     System.Console.WriteLine();
        // }


        // Un estadio tiene gradas con diferente número de asientos según la zona. Cada asiento ocupado se marca con 1 y los libres con 0.

        // int[][] estadio = {
        //     new int[] { 1, 1, 1, 0, 1, 1 },
        //     new int[] { 1, 0, 1, 1 },
        //     new int[] { 0, 0, 1 },
        //     new int[] { 1, 1 }
        //     };

        //     int totalOcupados = 0;
        //     int totalLibres = 0;
        //     int gradaMasOcupada = 0;
        //     int maxOcupacion = 0;

        //     // Recorremos todas las gradas
        //     for (int i = 0; i < estadio.Length; i++)
        //     {
        //         int ocupadosEnGrada = 0;

        //         for (int j = 0; j < estadio[i].Length; j++)
        //         {
        //             if (estadio[i][j] == 1)
        //             {
        //                 ocupadosEnGrada++;
        //                 totalOcupados++;
        //             }
        //             else
        //             {
        //                 totalLibres++;
        //             }
        //         }

        //         if (ocupadosEnGrada > maxOcupacion)
        //         {
        //             maxOcupacion = ocupadosEnGrada;
        //             gradaMasOcupada = i;
        //         }
        //     }

        //     int totalAsientos = totalOcupados + totalLibres;

        //     // Porcentaje en enteros (redondeado)
        //     int porcentajeOcupacion = (totalOcupados * 100) / totalAsientos;

        //     // Mostrar resultados
        //     Console.WriteLine($"Total asientos ocupados: {totalOcupados}");
        //     Console.WriteLine($"Total asientos libres: {totalLibres}");
        //     Console.WriteLine($"Grada con más ocupación: {gradaMasOcupada} ({maxOcupacion} asientos ocupados)");
        //     Console.WriteLine($"Porcentaje total de ocupación del estadio: {porcentajeOcupacion}%");




    }
}