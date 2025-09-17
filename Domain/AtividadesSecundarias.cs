using Newtonsoft.Json;

namespace ConsultaCNPJ.Domain;

public class AtividadesSecundarias
{
    [JsonProperty("codigo")]
    public string Codigo { get; set; }

    [JsonProperty("descricao")]
    public string Descricao { get; set; }
}
