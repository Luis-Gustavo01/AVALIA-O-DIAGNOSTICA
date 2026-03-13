using System;

class Program
{
    static void Main()
    {
        int[] num = new int[10];
        int maior;

        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Digite o {i + 1}º número: ");
            num[i] = int.Parse(Console.ReadLine());
        }

        maior = num[0];

        for (int i = 1; i < 10; i++)
        {
            if (num[i] > maior)
            {
                maior = num[i]; 
            }
        }
        Console.WriteLine($"\nO maior número digitado foi: {maior}");
    }
}