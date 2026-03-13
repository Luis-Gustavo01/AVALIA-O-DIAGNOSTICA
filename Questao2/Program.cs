using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite o número inicial: ");
        int numIn = int.Parse(Console.ReadLine());

        Console.Write("Digite o número final: ");
        int numFin = int.Parse(Console.ReadLine());

        if (numIn < numFin)
        {
            Console.WriteLine($"\nImprimindo números de {numIn} até {numFin}:");
            
            for (int i = numIn; i <= numFin; i++)
            {
                Console.WriteLine(i);
            }
        }
        else
        {
            Console.WriteLine("Erro: O número inicial deve ser menor que o número final.");
        }
    }
}