using System.Reflection;

public class Program
{
    public static void Main(string[] args)
    {
        // Ejercicio 2: Revisar si un producto está agotado


        // Arreglo que representa los productos SIN existencia
        // Si un producto aparece aquí, NO está disponible
        string[] agotados = new string[15]
        {
            "Laptop",
            "Teléfono",
            "Auriculares",
            "Reloj",
            "Teclado",
            "Mouse",
            "Monitor",
            "Camara",
            "Impresora",
            "Tablet",
            "Bocina",
            "Disco duro",
            "Memoria USB",
            "Power Bank",
            "Router Wi-Fi"
        };


        // ENTRADA DEL USUARIO
        // Se solicita el producto y se valida que no esté vacío
        Console.WriteLine("Ingresa el nombre del producto para verificar su disponibilidad: ");
        string input = Console.ReadLine();

        // Variable que almacenará el mensaje final de resultado
        string mensaje = "";

        // Validación: no permitir entradas vacías o nulas
        while (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("No se puede ingresar un valor vacio. Ingresa un valor valido nuevamente:");
            input = Console.ReadLine();
        }


        // ALGORITMO: Búsqueda Secuencial
        // Recorre el arreglo comparando cada elemento con el input
        // Usa OrdinalIgnoreCase para ignorar mayúsculas/minúsculas
        // Complejidad: O(n) en el peor caso
        for (int i = 0; i < agotados.Length; i++)
        {
             // Producto encontrado en la lista de agotados → NO disponible
            if(agotados[i].Equals(input, StringComparison.OrdinalIgnoreCase))
            {
                mensaje = $"El producto \"{input}\" esta AGOTADO. Posición en lista: \"{i}\"";
                break; // No es necesario seguir recorriendo por lo tanto sale del bucle
            }
            mensaje = $"El producto \"{input}\" está disponible.";   
        }

        // Imprime el resultado
        Console.WriteLine(mensaje);
        
    }
}