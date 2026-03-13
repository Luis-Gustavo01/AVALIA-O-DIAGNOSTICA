using System;

class Program
{
    static void Main()
    {
        string[,] salaDeAula = new string[5, 2];
        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("\n===== Menu =====");
            Console.WriteLine("1 - Cadastrar aluno");
            Console.WriteLine("2 - Listar alunos");
            Console.WriteLine("3 - Média das notas");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    for (int i = 0; i < 5; i++)
                    {
                        Console.WriteLine($"\nCadastro do {i + 1}º aluno:");
                        Console.Write("Nome: ");
                        salaDeAula[i, 0] = Console.ReadLine();
                        Console.Write("Nota: ");
                        salaDeAula[i, 1] = Console.ReadLine();
                    }
                    Console.WriteLine("\nTodos os 5 alunos foram cadastrados!");
                    break;

                case "2":
                    Console.WriteLine("\n--- LISTA DE ALUNOS ---");
                    for (int i = 0; i < 5; i++)
                    {
                        if (!string.IsNullOrEmpty(salaDeAula[i, 0]))
                        {
                            Console.WriteLine($"Aluno: {salaDeAula[i, 0]} | Nota: {salaDeAula[i, 1]}");
                        }
                    }
                    break;

                case "3":
                    double soma = 0;
                    int contagem = 0;
                    for (int i = 0; i < 5; i++)
                    {
                        if (!string.IsNullOrEmpty(salaDeAula[i, 1]))
                        {
                            soma += double.Parse(salaDeAula[i, 1]);
                            contagem++;
                        }
                    }
                    if (contagem > 0)
                    {
                        double media = soma / contagem;
                        Console.WriteLine($"\nA média da turma é: {media:F2}");
                    }
                    else
                    {
                        Console.WriteLine("\nNenhuma nota cadastrada ainda.");
                    }
                    break;

                case "4":
                    Console.WriteLine("Encerrando sistema...");
                    continuar = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }
}