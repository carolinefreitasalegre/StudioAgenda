using Mapster;
using StudioAgenda.Application.Validacoes;
using StudioAgenda.Communication.Respostas;
using StudioAgenda.Domain.Dtos.Requisicoes;
using StudioAgenda.Domain.Enums;
using StudioAgenda.Domain.Identidade;
using StudioAgenda.Domain.Repositorios;
using StudioAgenda.Domain.Repositorios.Agenda;
using StudioAgenda.Domain.Repositorios.Profissional;
using StudioAgenda.Exceptions.ExceptionsBase;

namespace StudioAgenda.Application.UseCases.Agenda;

public class RegistrarAgenda : IRegistrarAgenda
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRegistrarAgendaRepository _repository;
    private readonly ILeituraAgendaRepository _leituraAgendaRepository;
    private readonly IUsuarioLogado _usuarioLogado;
    private ILeituraProfissionalRepository _profissionalRepository;

    public RegistrarAgenda(IUnitOfWork unitOfWork, IRegistrarAgendaRepository repository, 
        IUsuarioLogado usuarioLogado, ILeituraAgendaRepository leituraAgendaRepository, ILeituraProfissionalRepository profissionalRepository)
    {
        _unitOfWork = unitOfWork;
        _repository = repository;
        _usuarioLogado = usuarioLogado;
        _leituraAgendaRepository = leituraAgendaRepository;
        _profissionalRepository =  profissionalRepository;
    }

    public async Task<RespostaRegistroAgendaJson> Execute(RequisicaoRegistrarAgenda dados)
    {
        await ValidarDadosEntrada(dados);
    
        var id = await _usuarioLogado.PegarCliente();
        

        var agendaRegistrada = dados.Adapt<Domain.Entidades.Agenda>();
      
        await _repository.RegistrarAgenda(agendaRegistrada);
     
        await _unitOfWork.Commit();
        
        var resposta = agendaRegistrada.Adapt<RespostaRegistroAgendaJson>();
        resposta.Id = agendaRegistrada.Id;
        return resposta;
    }

    private async Task ValidarDadosEntrada(RequisicaoRegistrarAgenda dados)
    {
        var validacao = new ValidacaoRegistrarAgenda();
        
        var resultado = await validacao.ValidateAsync(dados);

        var duracao = ObterDuracaoEmMinutos(dados.Servico);
        
        var inicio = dados.HoraInicio;
        var fim = dados.HoraInicio.AddMinutes(duracao);
        var data = dados.Data;
        
        dados.HoraFim =  fim;
   
        var existeConflito = await _leituraAgendaRepository.ExisteConflito(data, inicio, fim, status: EStatusAgendamento.Aberto);

        
        if (existeConflito)
        {
            resultado.Errors.Add(new FluentValidation.Results.ValidationFailure(
                string.Empty, "Escolha um horário disponível."));
        }
        
        if (!resultado.IsValid)
        {
            var errorMessage = resultado.Errors
                .Select(erro => erro.ErrorMessage).ToList();
            throw new ErrorOnValidationAgendaException(errorMessage);
        }
       
    }
    
    private static int ObterDuracaoEmMinutos(EServicos servico) => servico switch
    {
        EServicos.ComboPeMao => 60,
        _ => 30
    };
}