class ItemPedido
{
    public Produto Produto;
    public int Quantidade;

    public ItemPedido(Produto produto, int quantidade)
    {
        Produto = produto;
        Quantidade = quantidade;
    }

    public decimal CalcularTotal()
    {
        return Produto.Preco * Quantidade;
    }
}
