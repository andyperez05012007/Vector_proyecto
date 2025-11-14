using System;
using System.Windows.Forms;

class Program
{
    static void Main()
    {
        Graph grafo = new Graph();

        string opcion = "";
        while (opcion != "1" && opcion != "2" && opcion != "3" && opcion != "4" && opcion != "5")
        {
            Console.WriteLine("###### M e n u ######");
            Console.WriteLine("Seleccione una operación:");
            Console.WriteLine("1. Suma de vectores");
            Console.WriteLine("2. Resta de vectores");
            Console.WriteLine("3. Multiplicación de vectores");
            Console.WriteLine("4. Multiplicación de matriz 3x3 por escalar");
            Console.WriteLine("5. Multiplicación de matriz 2x2 por escalar");
            Console.Write("Opción: ");
            opcion = Console.ReadLine();
        }

        if (opcion == "4")
        {
            MatrizPorEscalar3x3();
            return;
        }
        else if (opcion == "5")
        {
            MatrizPorEscalar2x2();
            return;
        }

        decimal x1 = LeerDecimal("Ingrese coordenada X en el primer vector: ");
        decimal x2 = LeerDecimal("Ingrese coordenada X en el segundo vector: ");
        decimal y1 = LeerDecimal("Ingrese coordenada Y en el primer vector: ");
        decimal y2 = LeerDecimal("Ingrese coordenada Y en el segundo vector: ");

        decimal resultadox = 0;
        decimal resultadoy = 0;

        switch (opcion)
        {
            case "1":
                resultadox = x1 + x2;
                resultadoy = y1 + y2;
                Console.WriteLine($"Resultado de la suma: ({resultadox}, {resultadoy})");
                break;
            case "2":
                resultadox = x1 - x2;
                resultadoy = y1 - y2;
                Console.WriteLine($"Resultado de la resta: ({resultadox}, {resultadoy})");
                break;
            case "3":
                resultadox = x1 * x2;
                resultadoy = y1 * y2;
                Console.WriteLine($"Resultado de la multiplicación: ({resultadox}, {resultadoy})");
                break;
        }

        grafo.AgregarVector((float)resultadox, (float)resultadoy);
        Console.WriteLine($"Vector agregado al plano: ({resultadox}, {resultadoy})");

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new PlanoForm(grafo));
    }

    static decimal LeerDecimal(string mensaje)
    {
        decimal valor;
        Console.Write(mensaje);
        while (!decimal.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write("Entrada inválida. Intente de nuevo: ");
        }
        return valor;
    }

    public static void MatrizPorEscalar3x3()
    {
        decimal[,] matriz = new decimal[3, 3];
        int escalar;

        Console.Write("Ingrese el escalar: ");
        while (!int.TryParse(Console.ReadLine(), out escalar))
        {
            Console.Write("Entrada inválida. Ingrese un número entero: ");
        }

        Console.WriteLine("\nIngrese los valores de la matriz 3x3:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"[{i},{j}]: ");
                while (!decimal.TryParse(Console.ReadLine(), out matriz[i, j]))
                {
                    Console.Write("Entrada inválida. Intente de nuevo: ");
                }
            }
        }

        Console.WriteLine("\nMatriz original:");
        MostrarMatriz(matriz);

        Console.WriteLine($"\nMatriz multiplicada por el escalar {escalar}:");
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                matriz[i, j] *= escalar;

        MostrarMatriz(matriz);
    }

    public static void MatrizPorEscalar2x2()
    {
        decimal[,] matriz = new decimal[2, 2];
        int escalar;

        Console.Write("Ingrese el escalar: ");
        while (!int.TryParse(Console.ReadLine(), out escalar))
        {
            Console.Write("Entrada inválida. Ingrese un número entero: ");
        }

        Console.WriteLine("\nIngrese los valores de la matriz 2x2:");
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write($"[{i},{j}]: ");
                while (!decimal.TryParse(Console.ReadLine(), out matriz[i, j]))
                {
                    Console.Write("Entrada inválida. Intente de nuevo: ");
                }
            }
        }

        Console.WriteLine("\nMatriz original:");
        MostrarMatriz2x2(matriz);

        Console.WriteLine($"\nMatriz multiplicada por el escalar {escalar}:");
        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 2; j++)
                matriz[i, j] *= escalar;

        MostrarMatriz2x2(matriz);
    }

    static void MostrarMatriz(decimal[,] matriz)
    {
        for (int i = 0; i < matriz.GetLength(0); i++)
        {
            for (int j = 0; j < matriz.GetLength(1); j++)
            {
                Console.Write($"{matriz[i, j],8} ");
            }
            Console.WriteLine();
        }
    }

    static void MostrarMatriz2x2(decimal[,] matriz)
    {
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                Console.Write($"{matriz[i, j],8} ");
            }
            Console.WriteLine();
        }
    }
}