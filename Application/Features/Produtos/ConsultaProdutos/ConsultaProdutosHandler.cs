using Domain.Entities;
using Domain.Interfaces;

namespace Application.Features.Produtos.ConsultaProdutos
{
    public class ConsultaProdutosHandler(
        IGlobalRepository<Produto> produtoRepository)
    {       
        private readonly IGlobalRepository<Produto> _repository = produtoRepository; 
    
        public async Task<IEnumerable<ConsultaProdutosResult>> HandleAsync(ConsultaProdutosQuery query)
        {            
            var result = await _repository.GetAsync(predicado: x => 
                (x.Nome.Contains(query.Nome) || string.IsNullOrWhiteSpace(query.Nome)), 
                campoOrdenacao: "Nome", 
                includesEntidades: "");

            return result.Select(x => new ConsultaProdutosResult (x.Id, x.Nome, x.Preco));            
        }
    }
}