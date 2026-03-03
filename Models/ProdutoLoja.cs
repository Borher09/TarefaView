namespace atividadeView.Models;

public class ProdutoLoja
{
    public int Id { get; set; }
    public string NomeProduto { get; set; }
    public string Descricao { get; set; }
    public decimal Preco { get; set; }
    public bool PossuiEstoque { get; set; }
    
}