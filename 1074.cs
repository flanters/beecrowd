namespace _1074
{
    using System;

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Digite a quantidade de números:");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                int x = int.Parse(Console.ReadLine());

                if (x == 0)
                {
                    Console.WriteLine("NULL");
                }
                else
                {
                    // Verifica Par ou Ímpar
                    string paridade = (x % 2 == 0) ? "EVEN" : "ODD";

                    // Verifica Positivo ou Negativo
                    string sinal = (x > 0) ? "POSITIVE" : "NEGATIVE";

                    Console.WriteLine($"{paridade} {sinal}");
                }
            }
        }
    }

}
