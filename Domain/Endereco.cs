using Newtonsoft.Json;

namespace ConsultaCNPJ.Domain;

public class Endereco
{
    [JsonProperty("tipo_logradouro")]
    public string TipoLogradouro { get; set; }

    [JsonProperty("logradouro")]
    public string Logradouro { get; set; }

    [JsonProperty("numero")]
    public string Numero { get; set; }

    [JsonProperty("complemento")]
    public string Complemento { get; set; }

    [JsonProperty("bairro")]
    public string Bairro { get; set; }

    [JsonProperty("cep")]
    public string Cep { get; set; }

    [JsonProperty("uf")]
    public string Uf { get; set; }

    [JsonProperty("municipio")]
    public string Municipio { get; set; }
}
