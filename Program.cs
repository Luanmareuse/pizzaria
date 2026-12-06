using System;

class Program
{
    static Produto[] produtos =
    {
        new Produto("Pizza Calabresa - Pequena", 30),
        new Produto("Pizza Calabresa - Grande", 45),
        new Produto("Pizza Mussarela - Pequena", 30),
        new Produto("Pizza Mussarela - Grande", 45),
        new Produto("Pizza Frango - Pequena", 35),
        new Produto("Pizza Frango - Grande", 50),
        new Produto("Refrigerante 2L", 12),
        new Produto("Suco 1L", 8),
        new Produto("Água 500ml", 4)
    };

    static Pedido pedido = new Pedido();

    static int LerNumero()
    {
        int numero;

        while (!int.TryParse(Console.ReadLine(), out numero))
        {
            Console.Write("Digite um número válido: ");
        }

        return numero;
    }

    static void VisualizarProdutos()
    {
        Console.WriteLine("\n--- PRODUTOS ---");

        for (int i = 0; i < produtos.Length; i++)
        {
            Console.WriteLine(
                (i + 1) + " - " +
                produtos[i].Nome +
                " | R$ " + produtos[i].Preco
            );
        }

        Console.WriteLine("0 - Voltar");
        Console.Write("\nEscolha um produto: ");

        int escolha = LerNumero();

        if (escolha == 0)
        {
            return;
        }

        if (escolha < 1 || escolha > produtos.Length)
        {
            Console.WriteLine("Opção inválida.");
            return;
        }

        Console.Write("Digite a quantidade: ");
        int quantidade = LerNumero();

        if (quantidade <= 0)
        {
            Console.WriteLine("Quantidade inválida.");
            return;
        }

        pedido.AdicionarItem(produtos[escolha - 1], quantidade);
    }

    static void Main()
    {
        int opcao = 0;

        do
        {
            Console.WriteLine("\n======================");
            Console.WriteLine("       PIZZARIA");
            Console.WriteLine("======================");
            Console.WriteLine("1 - Visualizar Produtos");
            Console.WriteLine("2 - Visualizar Itens do Pedido");
            Console.WriteLine("3 - Remover Itens do Pedido");
            Console.WriteLine("4 - Finalizar Pedido");
            Console.WriteLine("5 - Sair");
            Console.Write("\nEscolha uma opção: ");

            opcao = LerNumero();

            if (opcao == 1)
            {
                VisualizarProdutos();
            }
            else if (opcao == 2)
            {
                pedido.VisualizarItens();
            }
            else if (opcao == 3)
            {
                pedido.VisualizarItens();

                if (pedido.QuantidadeItens > 0)
                {
                    Console.Write("\nDigite o número do item: ");
                    int numero = LerNumero();
                    pedido.RemoverItem(numero);
                }
            }
            else if (opcao == 4)
            {
                pedido.FinalizarPedido();
            }
            else if (opcao == 5)
            {
                Console.WriteLine("Sistema encerrado.");
            }
            else
            {
                Console.WriteLine("Opção inválida.");
            }

        } while (opcao != 5);
    }
}
