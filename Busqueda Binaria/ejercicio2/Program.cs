public class Program
{
    public static void Main(string[] args)
    {
        // Ejercicio 2: Validación de código de descuento


        // Arreglo de códigos de descuento ordenado ASCENDENTE
        // El orden es obligatorio para que la búsqueda binaria funcione
        int[] codigosDescuento = new int[]
        {
            1005, 1020, 1045, 2010, 2055,
            3001, 3078, 4000, 4321, 5000,
            6010, 7100, 8200, 9001, 9999
        };

        int codigoBuscado;


        // ALGORITMO: Búsqueda Binaria (función local)
        // Divide el arreglo en mitades para localizar el código.
        // Complejidad: O(log n)
        // Retorna: índice del código encontrado, o -1 si no existe
        int BusquedaBinaria(int[] listaCodigos, int objetivo)
        {
            int izquierda = 0;
            int derecha = listaCodigos.Length - 1;

            // <= garantiza que se revisa el caso de un solo elemento restante
            while(izquierda <= derecha)
            {

                // Cálculo del punto medio sin riesgo de desbordamiento
                int medio = izquierda + (derecha - izquierda) / 2;

                if(listaCodigos[medio] == objetivo)
                {
                    return medio; // Código encontrado: retorna su índice
                }

                if(listaCodigos[medio] < objetivo) //  siempre comparar [medio]
                {
                    // El código buscado está en la mitad derecha
                    izquierda = medio + 1;
                }
                else
                {
                    // El código buscado está en la mitad izquierda-
                    derecha = medio - 1;
                }
            }
            return -1; // El código no existe en el arreglo
        }


        // ENTRADA DEL USUARIO
        // Se valida que el input sea un número entero
        // int.TryParse evita que texto o decimales rompan el programa
        Console.WriteLine("Ingresa un codigo de descuento valido:");
        while(!int.TryParse(Console.ReadLine(), out codigoBuscado))
        {
            Console.WriteLine("El valor ingresado no valido. Por favor intente nuevamente.");
        }


        // resultado contiene el índice donde se halló el código
        // o -1 si no fue encontrado
        int resultado = BusquedaBinaria(codigosDescuento, codigoBuscado);

        if(resultado != -1)
        {
            Console.WriteLine($"El codigo de decuento \"{codigoBuscado}\" EXISTE");
        }
        else
        {
            Console.WriteLine($"El codigo de descuento \"{codigoBuscado}\" NO EXISTE");
        }


    }
}
