namespace metodos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            printsuma();
        }
        private static int sumar(int a,int b)
        {
            return a + b;
        }
        public static void printsuma()
        {
            int suma = sumar(10, 20);
            Console.WriteLine($"la suma es: {suma}");
        }
    }
}
