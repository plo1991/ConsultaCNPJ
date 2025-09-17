using Newtonsoft.Json;

namespace ConsultaCNPJ.Domain;

public class Situacao
{
    [JsonProperty("nome")]
    public string Nome { get; set; }

    [JsonProperty("data")]
    public DateTime Data { get; set; }

    [JsonProperty("motivo")]
    public string Motivo { get; set; }
}
