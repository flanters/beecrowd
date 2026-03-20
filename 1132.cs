namespace _1132
{
    using System;
    class Program
    {
        static void Main()
        {
            // Lê os dois números inteiros
            Console.WriteLine("Digite o primeiro número inteiro:");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o segundo número inteiro:");
            int y = int.Parse(Console.ReadLine());

            // Descobre qual é o menor e qual é o maior para o laço 'for'
            int inicio = Math.Min(x, y);
            int fim = Math.Max(x, y);

            int soma = 0;

            // Percorre todos os números entre eles (inclusive)
            for (int i = inicio; i <= fim; i++)
            {
                // Verifica se o número NÃO é divisível por 13
                if (i % 13 != 0)
                {
                    soma += i;
                }
            }

            // Exibe o resultado final
            Console.WriteLine("A soma dos números entre {0} e {1} (incluindo os próprios) que não são divisíveis por 13 é:", inicio, fim);
            Console.WriteLine(soma);
        }
    }

}
