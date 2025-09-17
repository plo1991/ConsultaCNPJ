using Newtonsoft.Json;

namespace ConsultaCNPJ.Domain;

public class Socio
{
    [JsonProperty("nome")]
    public string Nome { get; set; }

    [JsonProperty("cpf_cnpj")]
    public string CpfCnpj { get; set; }

    [JsonProperty("data_entrada")]
    public DateTime DataEntrada { get; set; }

    [JsonProperty("qualificacao")]
    public string Qualificacao { get; set; }
}
