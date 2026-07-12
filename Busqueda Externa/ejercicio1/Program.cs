using System;
using System.Diagnostics;
public class Program
{
    // Ejercicio 1: Verificar existencia de un cliente en registro masivo

    // SIMULACIÓN DE FUENTE EXTERNA
    // En un sistema real, este método leería un archivo en disco.
    // Aquí lo simulamos generando cédulas aleatoriamente.
    // Se usa una semilla fija (seed: 42) para que el arreglo
    // siempre sea el mismo y los resultados sean reproducibles.
    static string[] CargarRegistrosDescoDiscos(int cantidad)
    {
        string[] cedulas = new string[cantidad];
        Random rng = new Random(42);

        for (int i = 0; i < cantidad; i++)
        {
            // Formato de cédula dominicana: XXX-XXXXXXX-X
            cedulas[i] = $"{rng.Next(100, 999)}-{rng.Next(1000000, 9999999)}-{rng.Next(0, 9)}";
        }

        // Cédulas de prueba garantizadas para probar el programa
        cedulas[200] = "001-1234567-8";
        cedulas[750] = "002-9876543-1";
        cedulas[999] = "003-1111111-0";

        return cedulas;
    }

    // ALGORITMO: Búsqueda Externa Simulada (Secuencial)
    // En búsqueda externa los datos no están garantizados
    // de estar ordenados, por eso se usa búsqueda secuencial.
    // Complejidad: O(n) — recorre hasta encontrar o agotar registros
    // Retorna: índice del cliente encontrado, o -1 si no existe
    static int BusquedaExterna(string[] registros, string cedulaBuscada)
    {
        for (int i = 0; i < registros.Length; i++)
        {
            // Simula el "acceso a disco" comparando registro por registro
            if (registros[i].Equals(cedulaBuscada, StringComparison.OrdinalIgnoreCase))
            {
                return i; // Cliente encontrado: retorna su posición en el registro
            }
        }

        return -1; // La cédula no existe en el registro
    }

    public static void Main(string[] args)
    {
         // Simula la lectura de un archivo externo en disco
        Console.WriteLine("Cargando registros de clientes desde disco...");
        string[] clientes = CargarRegistrosDescoDiscos(1000);
        Console.WriteLine($"{clientes.Length} registros cargados.\n");

        // Cédulas disponibles para probar:
        Console.WriteLine("  Cédulas de prueba disponibles:");
        Console.WriteLine("  001-1234567-8  (posición 200)");
        Console.WriteLine("  002-9876543-1  (posición 750)");
        Console.WriteLine("  003-1111111-0  (posición 999)");


        // ENTRADA DEL USUARIO
        // Se valida que el campo no esté vacío
        Console.WriteLine("Ingresa la cédula del cliente a buscar (formato XXX-XXXXXXX-X):");
        string input = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("No se puede ingresar un valor vacío. Intenta nuevamente:");
            input = Console.ReadLine();
        }

        // MEDICIÓN DE TIEMPO
        // Se mide el tiempo de búsqueda para evidenciar el costo
        // de recorrer registros masivos (característica de búsqueda externa)
        Stopwatch cronometro = Stopwatch.StartNew();
        int resultado = BusquedaExterna(clientes, input);
        cronometro.Stop();

        // RESULTADO
        Console.WriteLine();
        if (resultado != -1)
        {
            Console.WriteLine($"Cliente con cédula \"{input}\" ENCONTRADO.");
            Console.WriteLine($"  Posición en el registro: {resultado}");
        }
        else
        {
            Console.WriteLine($"Cliente con cédula \"{input}\" NO ENCONTRADO en el registro.");
        }

        Console.WriteLine($"Registros revisados: {clientes.Length}");
        Console.WriteLine($"Tiempo de búsqueda:  {cronometro.Elapsed.TotalMilliseconds:F3} ms");
    
    }
}
