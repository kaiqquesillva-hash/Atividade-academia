using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<string> nomes = new List<string>();
    static List<string> grupos = new List<string>();
    static List<double> cargas = new List<double>();
    static List<int> repeticoes = new List<int>();

    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1 - Adicionar exercício");
            Console.WriteLine("2 - Listar exercícios");
            Console.WriteLine("3 - Buscar exercício por nome");
            Console.WriteLine("4 - Filtrar por grupo muscular");
            Console.WriteLine("5 - Calcular carga total");
            Console.WriteLine("6 - Exercício mais pesado");
            Console.WriteLine("7 - Remover exercício");
            Console.WriteLine("0 - Sair");

            int.TryParse(Console.ReadLine(), out opcao);

            switch (opcao)
            {
                case 1: Adicionar(); break;
                case 2: Listar(); break;
                case 3: Buscar(); break;
                case 4: Filtrar(); break;
                case 5: CargaTotal(); break;
                case 6: MaisPesado(); break;
                case 7: Remover(); break;
                case 0: Console.WriteLine("Saindo..."); break;
                default: Console.WriteLine("Opção inválida."); break;
            }

        } while (opcao != 0);
    }

    static void Adicionar()
    {
        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("Nome inválido.");
            return;
        }

        Console.Write("Grupo muscular: ");
        string grupo = Console.ReadLine();

        double carga;
        Console.Write("Carga (kg): ");
        if (!double.TryParse(Console.ReadLine(), out carga) || carga < 0)
        {
            Console.WriteLine("Carga inválida.");
            return;
        }

        int reps;
        Console.Write("Repetições: ");
        if (!int.TryParse(Console.ReadLine(), out reps) || reps < 1)
        {
            Console.WriteLine("Repetições inválidas.");
            return;
        }

        nomes.Add(nome);
        grupos.Add(grupo);
        cargas.Add(carga);
        repeticoes.Add(reps);

        Console.WriteLine("Exercício adicionado!");
    }

    static void Listar()
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        for (int i = 0; i < nomes.Count; i++)
        {
            Console.WriteLine($"{nomes[i]} - {grupos[i]} - {cargas[i]}kg - {repeticoes[i]} reps");
        }
    }

    static void Buscar()
    {
        Console.Write("Digite o nome: ");
        string nome = Console.ReadLine();

        int index = nomes.FindIndex(n => n.ToLower() == nome.ToLower());

        if (index == -1)
        {
            Console.WriteLine("Exercício não encontrado.");
            return;
        }

        Console.WriteLine($"{nomes[index]} - {grupos[index]} - {cargas[index]}kg - {repeticoes[index]} reps");
    }

    static void Filtrar()
    {
        Console.Write("Grupo muscular: ");
        string grupo = Console.ReadLine();

        var resultado = nomes
            .Select((n, i) => new { Nome = n, Grupo = grupos[i] })
            .Where(x => x.Grupo.ToLower() == grupo.ToLower());

        if (!resultado.Any())
        {
            Console.WriteLine("Nenhum exercício encontrado.");
            return;
        }

        foreach (var item in resultado)
        {
            Console.WriteLine(item.Nome);
        }
    }

    static void CargaTotal()
    {
        if (cargas.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        double total = cargas.Sum();
        Console.WriteLine($"Carga total: {total} kg");
    }

    static void MaisPesado()
    {
        if (cargas.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        double max = cargas.Max();
        int index = cargas.IndexOf(max);

        Console.WriteLine($"Mais pesado: {nomes[index]} - {max} kg");
    }

    static void Remover()
    {
        Console.Write("Nome para remover: ");
        string nome = Console.ReadLine();

        int index = nomes.FindIndex(n => n.ToLower() == nome.ToLower());

        if (index == -1)
        {
            Console.WriteLine("Exercício não encontrado.");
            return;
        }

        nomes.RemoveAt(index);
        grupos.RemoveAt(index);
        cargas.RemoveAt(index);
        repeticoes.RemoveAt(index);

        Console.WriteLine("Removido com sucesso!");
    }
}
