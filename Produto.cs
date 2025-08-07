
internal class Produto
{
    public int Codigo { get; set; }
    public string Nome { get; set; }
    public decimal Preco { get; set; }
    public int Estoque { get; set; }

    internal object ValorEstoque()
    {
        throw new NotImplementedException();
    }
}