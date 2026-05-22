namespace Domain.Entities
{
    public class Categoria(string nome, string descricao) : BaseEntity
    {
        public string Nome { get; } = nome;

        public string Descricao { get; } = descricao;
    }
}
