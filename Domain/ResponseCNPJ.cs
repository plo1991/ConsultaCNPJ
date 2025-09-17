using Newtonsoft.Json;

namespace ConsultaCNPJ.Domain;

public class ResponseCNPJ
{
    [JsonProperty("cnpj")]
    public string CNPJ { get; set; }

    [JsonProperty("razao_social")]
    public string RazaoSocial { get; set; }

    [JsonProperty("nome_fantasia")]
    public string NomeFantasia { get; set; }

    [JsonProperty("natureza_juridica")]
    public string NaturezaJuridica { get; set; }

    [JsonProperty("capital_social")]
    public string CapitalSocial { get; set; }

    [JsonProperty("data_inicio")]
    public DateTime DataInicio { get; set; }

    [JsonProperty("porte")]
    public string Porte { get; set; }

    [JsonProperty("tipo")]
    public string Tipo { get; set; }

    [JsonProperty("telefone1")]
    public string Telefone1 { get; set; }

    [JsonProperty("telefone2")]
    public string Telefone2 { get; set; }

    [JsonProperty("email")]
    public string Email { get; set; }

    [JsonProperty("situacao")]
    public Situacao Situacao { get; set; }

    [JsonProperty("endereco")]
    public Endereco Endereco { get; set; }

    [JsonProperty("simples")]
    public Simples Simples { get; set; }

    [JsonProperty("mei")]
    public Mei Mei { get; set; }

    [JsonProperty("socios")]
    public List<Socio> Socios { get; set; }

    [JsonProperty("atividade_principal")]
    public AtividadePrincipal AtividadePrincipal { get; set; }

    [JsonProperty("atividades_secundarias")]
    public List<AtividadesSecundarias> AtividadesSecundarias { get; set; }
}