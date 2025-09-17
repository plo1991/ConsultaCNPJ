using Newtonsoft.Json;

namespace ConsultaCNPJ.Domain;

public class AtividadePrincipal
{
    [JsonProperty("codigo")]
    public string Codigo { get; set; }

    [JsonProperty("descricao")]
    public string Descricao { get; set; }
}
