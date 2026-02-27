namespace flujo_de_control2
{
    internal class Program
    /*Utilizando bucles, crea un programa que permita al usuario introducir las 4 calificaciones 
de n cantidad de estudiantes, calcular el promedio y determinar si aprobó o reprobó, el 
resultado en pantalla debería ser de esta manera */
    {
        static void Main(string[] args)
        {
            Console.WriteLine("calificaciones");
            double n1, n2, n3, n4, prom;
            string estudiante, estatus;


            Console.WriteLine("ingrese la cantidad de estudiantes que desse");
            int cant = int.Parse(Console.ReadLine());

            for (int i = 0; i < cant; i++)
            {
                Console.WriteLine(" escriba el nombre del estudiante");
                estudiante = Console.ReadLine();
                Console.WriteLine("ingrese la nota1");
                n1 = double.Parse(Console.ReadLine());
                Console.WriteLine("ingrese la nota2");
                n2 = double.Parse(Console.ReadLine());
                Console.WriteLine("ingrese la nota3");
                n3 = double.Parse(Console.ReadLine());
                Console.WriteLine("ingrese la nota4");
                n4 = double.Parse(Console.ReadLine());

                prom = (n1 + n2 + n3 + n4) / 4;

                if (prom >= 70)
                {

                    estatus = "aprobado";

                }
                else
                {
                    estatus = "reprobado";
                }


                Console.WriteLine("-------------------------------------------------" +
                    "---------------------------------------------------------------");
                Console.WriteLine("estudiantes\t nota 1\t\t  nota 2\t  nota 3\t  nota 4\t promedio\t  estatus\t");
                Console.WriteLine($"{estudiante}\t\t {n1}\t\t  {n2}\t\t {n3}\t\t {n4}\t\t {prom}\t\t {estatus}\t");

                Console.WriteLine("-------------------------------------------------------" +
                      "------------------------------------------------------------");




            }


        }

    }
}
