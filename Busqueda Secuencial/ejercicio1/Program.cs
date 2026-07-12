public class Program
{
    public static void Main(string[] args)
    {
        // Ejercicio 1: Verificar asistencia en lista

        // Arreglo que representa la lista de estudiantes inscritos
        string[] nombreEstudiantes = new string[10]
        {
            "Pedro",
            "Maximo",
            "Fofito",
            "Francis",
            "Apolo",
            "Antonio",
            "Aarón",
            "Welvis",
            "Diomar",
            "Jhuliana"
        };

        // Nombre del estudiante que se desea buscar
        string nombreBuscado = "Maximo";

         // Variable bandera: indica si el estudiante fue encontrado
        bool existe = false;

        // ALGORITMO: Busqueda Secuencial 
        // Recorre el arreglo elemento por elemento desde el índice 0
        // hasta encontrar el nombre o llegar al final
        // Complejidad: O(n) en el peor caso
        for (int i = 0; i < nombreEstudiantes.Length; i++)
        {
            // Comparar el elemento actual con el nombre buscado
            if(nombreEstudiantes[i] == nombreBuscado)
            {
                existe = true; // Se encontró el estudiante y marca la variable "existe" como true
                break;      // Sale del bucle 
            }
           
        }

        // Se evalúa DESPUÉS del ciclo, cuando "existe" ya
        // tiene su valor definitivo
        string resultado = existe == true ? "existe" : "no existe";
        Console.WriteLine($"El estudiante {nombreBuscado}: {resultado}");
    }
}