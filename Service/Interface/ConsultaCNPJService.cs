using ConsultaCNPJ.Domain;
using ConsultaCNPJ.Domain.Helpers;
using Newtonsoft.Json;

namespace ConsultaCNPJ.Service.Interface
{
    public class ConsultaCNPJService : IConsultaCNPJService
    {
        private const string BaseUrl = "https://api.invertexto.com/v1/cnpj/";
        private static readonly HttpClient httpClient = new HttpClient();
        private readonly TokenSettings _tokenSettings;

        public ConsultaCNPJService(TokenSettings tokenSettings) 
        { 
            _tokenSettings = tokenSettings;
        }

        public async Task<ResponseCNPJ> ConsultaCNPJ(string cnpj)
        {
            string url = $"{BaseUrl}{cnpj}";
            string key = _tokenSettings.key;

            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {key}");

            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    ResponseCNPJ? result = JsonConvert.DeserializeObject<ResponseCNPJ>(jsonResponse);
                    
                    if (result == null)
                        throw new Exception("Resposta da API não pôde ser desserializada para ResponseCNPJ.");
                    
                    return result;
                }
                else
                {
                    throw new Exception($"Erro ao consultar o CNPJ: {response.StatusCode}");
                }

            }
            catch(Exception ex)
            {
                throw new Exception($"Ocorreu um erro ao tentar consultar o CNPJ: {ex.Message}");
            }



            throw new NotImplementedException();
        }
    }
}
