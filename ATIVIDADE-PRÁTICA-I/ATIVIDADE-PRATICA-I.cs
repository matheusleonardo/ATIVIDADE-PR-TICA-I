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
        int opcao = -1;

        while (opcao != 0)
        {
            Console.WriteLine("--- MENU ---");
            Console.WriteLine("1 - adicionar exercicio");
            Console.WriteLine("2 - listar exercicio");
            Console.WriteLine("3 - buscar exercicio por nome");
            Console.WriteLine("4 - filtrar por grupo muscular");
            Console.WriteLine("5 - calcular carga total");
            Console.WriteLine("6 - mostrar exercicio mais pesado");
            Console.WriteLine("7 - deletar exercicio");
            Console.WriteLine("0 - sair");

            Console.Write("Escolha: ");

            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out opcao))
            {
                Console.WriteLine("informe apenas opcoes validas.");
                continue;
            }

            switch (opcao)
            {
                case 1: Adicionar(); break;
                case 2: Listar(); break;
                case 3: Buscar(); break;
                case 4: Filtrar(); break;
                case 5: CalcularCarga(); break;
                case 6: MaisPesado(); break;
                case 7: Remover(); break;
                case 0: Console.WriteLine("Saindo..."); break;
                default: Console.WriteLine("Opção inexistente"); break;
            }
        }
    }

    static void Adicionar()
    {
        Console.Write("nome: ");
        string nome = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("nome invalido");
            return;
        }

        Console.Write("grupo muscular: ");
        string grupo = Console.ReadLine();

        Console.Write("carga em (kg): ");
        if (!double.TryParse(Console.ReadLine(), out double carga) || carga < 0)
        {
            Console.WriteLine("carga invalida");
            return;
        }

        Console.Write("quant. de repeticoes: ");
        if (!int.TryParse(Console.ReadLine(), out int reps) || reps < 1)
        {
            Console.WriteLine("repeticoes invalidas");
            return;
        }

        nomes.Add(nome);
        grupos.Add(grupo);
        cargas.Add(carga);
        repeticoes.Add(reps);

        Console.WriteLine("exercicio cadastrado!");
    }

    static void Listar()
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("lista sem nada");
            return;
        }

        for (int i = 0; i < nomes.Count; i++)
        {
            Console.WriteLine($"{nomes[i]} - {grupos[i]} - {cargas[i]}kg - {repeticoes[i]} repeticoes");
        }
    }

    static void Buscar()
    {
        Console.Write("qual o nome: ");
        string nome = Console.ReadLine();

        for (int i = 0; i < nomes.Count; i++)
        {
            if (nomes[i].ToLower() == nome.ToLower())
            {
                Console.WriteLine($"{nomes[i]} - {grupos[i]} - {cargas[i]}kg - {repeticoes[i]} repeticoes");
                return;
            }
        }

        Console.WriteLine("esse exercicio nao existe");
    }

    static void Filtrar()
    {
        Console.Write("grupo muscular: ");
        string grupo = Console.ReadLine();

        bool encontrou = false;

        for (int i = 0; i < grupos.Count; i++)
        {
            if (grupos[i].ToLower() == grupo.ToLower())
            {
                Console.WriteLine(nomes[i]);
                encontrou = true;
            }
        }

        if (!encontrou)
        {
            Console.WriteLine("nenhum exercicio encontrado");
        }
    }

    static void CalcularCarga()
    {
        if (cargas.Count == 0)
        {
            Console.WriteLine("lista sem nada");
            return;
        }

        double total = 0;

        foreach (var c in cargas)
        {
            total += c;
        }

        Console.WriteLine("carga total: " + total + " kg");
    }

    static void MaisPesado()
    {
        if (cargas.Count == 0)
        {
            Console.WriteLine("lista sem nada");
            return;
        }

        double maior = cargas[0];
        int indice = 0;

        for (int i = 1; i < cargas.Count; i++)
        {
            if (cargas[i] > maior)
            {
                maior = cargas[i];
                indice = i;
            }
        }

        Console.WriteLine($"mais pesado: {nomes[indice]} - {maior}kg");
    }

    static void Remover()
    {
        Console.Write("nome do exercicio: ");
        string nome = Console.ReadLine();

        for (int i = 0; i < nomes.Count; i++)
        {
            if (nomes[i].ToLower() == nome.ToLower())
            {
                nomes.RemoveAt(i);
                grupos.RemoveAt(i);
                cargas.RemoveAt(i);
                repeticoes.RemoveAt(i);

                Console.WriteLine("exercicio removido!");
                return;
            }
        }

        Console.WriteLine("exercicio nao foi encontrado");
    }
}