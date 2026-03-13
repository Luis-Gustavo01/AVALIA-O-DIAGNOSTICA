using System;

class Program
{
    static void Main()
    {
        bool cont = true;

        while (cont)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1 - Somar dois números");
            Console.WriteLine("2 - Subtrair dois números");
            Console.WriteLine("3 - Multiplicar dois números");
            Console.WriteLine("4 - Dividir dois números");
            Console.WriteLine("5 - Sair");
            Console.Write("Escolha uma opção: ");

            string opcao = Console.ReadLine();

            if (opcao == "5") 
            {
                Console.WriteLine("Finalizando programa");
                break; 
            }

            if (opcao == "1" || opcao == "2" || opcao == "3" || opcao == "4")
            {
                Console.Write("Digite o primeiro número:");
                double n1 = double.Parse(Console.ReadLine());

                Console.Write("Digite o segundo número:");
                double n2 = double.Parse(Console.ReadLine());

                double result = 0;

                switch (opcao)
                {
                    case "1":
                        result = n1 + n2;
                        Console.WriteLine($"Resultado da Soma: {result}");
                        break;
                    case "2":
                        result = n1 - n2;
                        Console.WriteLine($"Resultado da Subtração: {result}");
                        break;
                    case "3":
                        result = n1 * n2;
                        Console.WriteLine($"Resultado da Multiplicação: {result}");
                        break;
                    case "4":
                        if (n2 != 0) {
                            result = n1 / n2;
                            Console.WriteLine($"Resultado da Divisão: {result}");
                        } else {
                            Console.WriteLine("Erro: Não é possível dividir por zero.");
                        }
                        break;
                }
            }
            else
            {
                Console.WriteLine("Opção inválida! Tente novamente.");
            }
        }
    }
}