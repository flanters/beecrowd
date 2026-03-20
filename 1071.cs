using System;

class Program
{
    static void Main()
    {
        //1071 - Soma de Impares Consecutivos I
        // Lê os dois valores
        Console.WriteLine("Digite dois números inteiros:");
        int x = int.Parse(Console.ReadLine());
        int y = int.Parse(Console.ReadLine());

        // Identifica o menor e o maior para definir o intervalo
        int menor = Math.Min(x, y);
        int maior = Math.Max(x, y);

        int soma = 0;

        // Percorre os números entre eles (excluindo os próprios X e Y)
        for (int i = menor + 1; i < maior; i++)
        {
            if (i % 2 != 0)
            {
                soma += i;
            }
        }

        Console.WriteLine(soma);
    }
}
