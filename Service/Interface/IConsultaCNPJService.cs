using ConsultaCNPJ.Domain;

namespace ConsultaCNPJ.Service.Interface
{
    public interface IConsultaCNPJService
    {
        Task<ResponseCNPJ> ConsultaCNPJ(string cnpj);
    }
}
