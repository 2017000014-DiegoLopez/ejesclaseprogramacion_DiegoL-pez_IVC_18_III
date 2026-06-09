internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("DATOS ACADEMICOS \nNombre: Diego López" +
            "\nGrado: IV C"+
            "Clave: 18");

        //Crear e inicializar el arreglo
        int[] edadPersonas = new int[7];
        int cantidadPersonasMayores = 0;
        int i;
        int total;
        int Menoresdeedad;
        //Llenar el arreglo
        for (int i = 0; i<edadPersonas.Length ; i++)
        {
            Console.WriteLine("Ingrese la edad de la persona "+
                (i+1)+": ");
            edadPersonas[i] = Convert.ToInt32(Console.ReadLine());

            if (edadPersonas[i]>=18)
            {
                cantidadPersonasMayores++;
                //cantidadPersonasMayores++;=cantidadPersonasMayores+1
                
            }
            else
            {
                Menoresdeedad;
            }


        }
        //Resultado
        Console.WriteLine();

        Console.WriteLine("Cantidad de personas mayores de edad:"+cantidadPersonasMayores);
        Console.WriteLine("Cantidad de personas menores de edad:" + Menoresdeedad);
        Console.WriteLine("Total de personas:" + i);
    }

}
