namespace _1133
{
    using System;

    class Program
    {
        static void Main()
        {
            // Lê os dois valores inteiros
            Console.WriteLine("Digite o primeiro número inteiro:");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o segundo número inteiro:");
            int y = int.Parse(Console.ReadLine());

            // Identifica o menor e o maior para garantir a ordem crescente
            int inicio = Math.Min(x, y);
            int fim = Math.Max(x, y);

            // Percorre os números ENTRE eles (exclusivo: i = inicio + 1)
            for (int i = inicio + 1; i < fim; i++)
            {
                // Verifica se o resto da divisão por 5 é 2 OU 3
                if (i % 5 == 2 || i % 5 == 3)
                {
                    Console.WriteLine("Números entre o primeiro e o segundo que, ao serem divididos por 5, tenham resto igual a 2 ou 3: ");
                    Console.WriteLine(i);
                }
            }
        }
    }

}
