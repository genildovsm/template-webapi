namespace Api.Models.Requests
{
    public class ConsultaProdutosRequest
    {
        public string Nome { get; set; } = string.Empty;

        public decimal? Preco { get; set; }
    }
}
