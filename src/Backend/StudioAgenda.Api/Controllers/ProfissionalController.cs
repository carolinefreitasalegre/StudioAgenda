using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudioAgenda.Application.UseCases.Agenda.LeituraAgenda;
using StudioAgenda.Application.UseCases.Profissional.Registrar;
using StudioAgenda.Communication.Respostas;
using StudioAgenda.Domain.Dtos.Requisicoes;
using StudioAgenda.Domain.Repositorios.Profissional;

namespace StudioAgenda.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProfissionalController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(RespostaRegistroProfissionalJson), StatusCodes.Status201Created)]
        public async Task<IActionResult> AdicionarProfissional([FromBody] RequisicaoRegistrarProfissional profissional, [FromServices] IRegistrarProfissional dados)
        {
            var resposta = await dados.Execute(profissional);
            return Created("", resposta);
        }
        [HttpGet("minha-agenda")]
        [Authorize(Roles = "Profissional")]
        [ProducesResponseType(typeof(RespostaRegistroAgendaJson), StatusCodes.Status200OK)]
        public async Task<IActionResult> VerAgenda([FromServices] ILeituraAgendaPorProfissionalUseCase profissionalUseCase)
        {
            var resposta = await profissionalUseCase.Execute();
            return Ok(resposta);
        }

        [HttpGet("profissionais")]
        [ProducesResponseType(typeof(RespostaPerfilUsuarioJson), StatusCodes.Status200OK)]

        public async Task<IActionResult> Profissionais([FromServices] ILeituraProfissionalRepository profissionalRepository)
        {
            var profissionais = await profissionalRepository.ListarProfissionais();
            return Ok(profissionais);
        }
    }
}
