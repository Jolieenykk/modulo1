namespace exercicio14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Método - CalcularMedia(double , double)");

            Console.WriteLine($"a media de suas notas é {CalcularMedia(7.0, 5.6, 9.5)}");
        }

        public static double CalcularMedia(double n1, double n2, double n3)
        {
            double resultado = (n1 + n2 + n3) / 3;
            return resultado;
        }


    }
}