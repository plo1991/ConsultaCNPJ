using Newtonsoft.Json;

namespace ConsultaCNPJ.Domain;

public class Mei
{
    [JsonProperty("optante_mei")]
    public string OptanteMei { get; set; }

    [JsonProperty("data_opcao")]
    public DateTime? DataOpcao { get; set; }

    [JsonProperty("data_exclusao")]
    public DateTime? DataExclusao { get; set; }
}
