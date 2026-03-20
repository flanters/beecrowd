namespace _1144
{
    using System;

    class Program
    {
        static void Main()
        {
            // Lê a quantidade de casos (N)
            Console.Write("Digite a quantidade de casos (N): ");
            int n = int.Parse(Console.ReadLine());

            // O laço vai de 1 até N
            for (int i = 1; i <= n; i++)
            {
                // Usamos 'long' para evitar erro com números muito grandes (> 6 dígitos)
                long iL = i;
                long quadrado = iL * iL;
                long cubo = iL * iL * iL;

                // Primeira linha: i, i², i³
                Console.WriteLine($"{iL} {quadrado} {cubo}");

                // Segunda linha: i, i² + 1, i³ + 1
                Console.WriteLine($"{iL} {quadrado + 1} {cubo + 1}");
            }
        }
    }

}
