using System.Text.Json.Serialization;

namespace test.Controllers;


public class film_analiz
{
    [JsonPropertyName("filmin_adi")]
    public string FilminAdi { get; set; }

    [JsonPropertyName("filmin_yapimcisi")]
    public string Yapimci { get; set; }

    [JsonPropertyName("konu_ozeti")]
    public string Ozet { get; set; }

    [JsonPropertyName("cikis_tarihi")]
    public string CikisTarihi { get; set; }
}
