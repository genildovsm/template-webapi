using Api.Models.Requests;
using Application.Features.Produtos.ConsultaProdutos;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProdutosController(
        ILogger<ProdutosController> logger,
        ConsultaProdutosHandler consultaProdutoHandler) : ControllerBase
    {
        private readonly ILogger<ProdutosController> _logger = logger;
        private readonly ConsultaProdutosHandler _consultaProdutoHandler = consultaProdutoHandler;

        [HttpGet("", Name = "ConsultaProdutos")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Consulta([FromQuery]ConsultaProdutosRequest request)
        {           
            var query = new ConsultaProdutosQuery(
                Nome: request.Nome, 
                Preco: request.Preco);

            var result = await _consultaProdutoHandler.HandleAsync(query);

            return Ok(result);            
        }       
    }
}
