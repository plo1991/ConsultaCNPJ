using Newtonsoft.Json;

namespace ConsultaCNPJ.Domain;

public class Simples
{
    [JsonProperty("optante_simples")]
    public string OptanteSimples { get; set; }

    [JsonProperty("data_opcao")]
    public DateTime? DataOpcao { get; set; }

    [JsonProperty("data_exclusao")]
    public DateTime? DataExclusao { get; set; }
}
