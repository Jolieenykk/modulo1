namespace exercicio8
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double notaAluno = 7.5;
            Console.WriteLine($"nota do aluno: {notaAluno}");
            if (notaAluno >= 9.0)
            {
                Console.WriteLine("conceito: A");
            }
            else if (notaAluno >= 8.0 && notaAluno < 9.0)
            {
                Console.WriteLine("conceito: B");
            }
            else if (notaAluno >= 7.0 && notaAluno < 8.0)
            {
                Console.WriteLine("conceito: C");
            }
            else if (notaAluno >= 6.0 && notaAluno < 7.0)
            {
                Console.WriteLine("conceito: D");
            }

            else if (notaAluno < 6.0)
            {
                Console.WriteLine("conceito: F");
            }

        }
    }
}

