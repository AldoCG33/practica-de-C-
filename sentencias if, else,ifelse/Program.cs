namespace sentencias_if__else_ifelse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ifstatenment();
            ifelseif();
            switchcase();
        }

        private static void ifstatenment()
        {
            int edad = 20;
            if (edad >= 18)
            
                Console.WriteLine("es mayor de edad");
            
            else
            
                Console.WriteLine("es menor de edad");
            
        }
        private static void ifelseif()
        {
            int edad = 65;
            if (edad < 18)
            {
                Console.WriteLine("es menor de edad");
            }
            else if (edad >= 18 && edad < 65)
            {
                Console.WriteLine("es mayor de edad");
            }
            else
            {
                Console.WriteLine("es adulto mayor");
            }
        }
        private static void switchcase()
        {
            int numero = 3;
            switch (numero)
            {
                case 1:
                    Console.WriteLine("el numero es 1");
                    break;
                case 2:
                    Console.WriteLine("el numero es 2");
                    break;
                case 3:
                    Console.WriteLine("el numero es 3");
                    break;
                default:
                    Console.WriteLine("el numero no es 1,2 o 3");
                    break;
            }
        }
    }
}
