namespace StudioAgenda.Domain.Repositorios.Profissional;

public interface ILeituraProfissionalRepository
{
    Task<bool> ExisteProfissionalAtivoEmail(string email);
    Task<List<Entidades.Profissional>> ListarProfissionais();

    Task<bool> ExisteProfissionalAtivoId(Guid id);
    Task<Entidades.Profissional?> ObterViaEmail(string email);
}