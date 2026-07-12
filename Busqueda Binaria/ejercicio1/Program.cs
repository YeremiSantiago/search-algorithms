public class Program
{
    public static void Main(string[] args)
    {
        // Ejercio 1: Buscar calificación especifica

         // Arreglo de notas finales ordenado de forma ASCENDENTE
        int[] notasFinales = new int[20]
        {
            5,
            10,
            15,
            20,
            25,
            30,
            35,
            40,
            45,
            50,
            57,
            60,
            65,
            75,
            80,
            83,
            85,
            90,
            95,
            100
        };

        // Calificación que el profesor desea verificar
        int notaBuscada = 96;

         // ALGORITMO: Búsqueda Binaria (función local)
         // Divide el arreglo en mitades sucesivas para localizar
         // el valor. Mucho más eficiente que la búsqueda secuencial.
         // Complejidad: O(log n)
         // Retorna: el índice del elemento encontrado, o -1 si no existe
        int busquedaBinaria(int[] califaciones, int objetivo)
        {
            int izquierda = 0;
            int derecha = califaciones.Length - 1;

            // El <= es crucial: permite revisar cuando queda un solo elemento
            while (izquierda <= derecha)
            {
                 // Se calcula el punto medio evitando desbordamiento de enteros
                int medio = izquierda + (derecha - izquierda) / 2;

                if (califaciones[medio] == objetivo)
                {
                    return medio; // Nota encontrada: retorna su índice
                }

                if (califaciones[medio] < objetivo)
                {
                     // El valor buscado está en la mitad derecha
                    izquierda = medio + 1;
                }
                else
                {
                    // El valor buscado está en la mitad izquierda
                    derecha = medio - 1;
                }
            }

            return -1; // La nota no existe en el arreglo
        }

        // RESULTADO
        // resultado contiene el ÍNDICE donde se encontró la nota,
        // o -1 si no fue encontrada. No es el valor en sí.
        int resultado = busquedaBinaria(notasFinales, notaBuscada);

        if(resultado != -1)
        {
            Console.WriteLine($"El estudiante SI OBTUVO la calificacion de \"{notaBuscada}\"");
        }
        else
        {
            Console.WriteLine($"El estudiante NO OBTUVO la calificacion de \"{notaBuscada}\"");
        }



    }
}