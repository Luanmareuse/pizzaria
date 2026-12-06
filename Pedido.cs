using System;

class Pedido
{
    public ItemPedido[] Itens = new ItemPedido[100];
    public int QuantidadeItens = 0;

    public void AdicionarItem(Produto produto, int quantidade)
    {
        if (QuantidadeItens < 100)
        {
            Itens[QuantidadeItens] = new ItemPedido(produto, quantidade);
            QuantidadeItens++;
            Console.WriteLine("Item adicionado!");
        }
        else
        {
            Console.WriteLine("Pedido cheio!");
        }
    }

    public void VisualizarItens()
    {
        if (QuantidadeItens == 0)
        {
            Console.WriteLine("Pedido vazio.");
            return;
        }

        decimal total = 0;

        Console.WriteLine("\n--- ITENS DO PEDIDO ---");

        for (int i = 0; i < QuantidadeItens; i++)
        {
            Console.WriteLine(
                (i + 1) + " - " +
                Itens[i].Produto.Nome +
                " | Quantidade: " + Itens[i].Quantidade +
                " | Total: R$ " + Itens[i].CalcularTotal()
            );

            total += Itens[i].CalcularTotal();
        }

        Console.WriteLine("\nValor total: R$ " + total);
    }

    public void RemoverItem(int numero)
    {
        if (numero < 1 || numero > QuantidadeItens)
        {
            Console.WriteLine("Número inválido.");
            return;
        }

        for (int i = numero - 1; i < QuantidadeItens - 1; i++)
        {
            Itens[i] = Itens[i + 1];
        }

        QuantidadeItens--;
        Console.WriteLine("Item removido!");
    }

    public void FinalizarPedido()
    {
        if (QuantidadeItens == 0)
        {
            Console.WriteLine("Pedido vazio.");
            return;
        }

        VisualizarItens();
        Console.WriteLine("\nPedido finalizado!");
        QuantidadeItens = 0;
    }
}
