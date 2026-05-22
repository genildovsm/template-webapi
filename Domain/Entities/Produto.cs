namespace Domain.Entities
{
    public class Produto : BaseEntity
    {
        public required string Nome { get; set; }
        public decimal Preco { get; set; }
    }

}
