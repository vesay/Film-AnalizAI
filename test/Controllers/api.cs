using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using System.Text.Json;

namespace test.Controllers 
{
    [Route("api/[controller]")] 
    [ApiController]
    public class txtController : ControllerBase
    {
        // Dosya yükleme işlemini yapan metod (Endpoint)
        [HttpPost("analyze-file")]
        public async Task<IActionResult> AnalyzeFile(IFormFile file)
        {
            // 1. Güvenlik Kontrolü
            if (file == null || file.Length == 0)
            {
                return BadRequest("Lütfen bir dosya seçin.");
            }

            // 2. Dpsya okuma (READING)
            // Dosyayı diske kaydetmeden, doğrudan RAM'de okuyoruz
            string dosyaIcerigi = "";
            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                dosyaIcerigi = await reader.ReadToEndAsync();
            }

            // Eğer dosya boşsa boşuna AI'ya gitmemek için 
            if (string.IsNullOrWhiteSpace(dosyaIcerigi))
                return BadRequest("Dosya içi boş veya okunmadı.");

            // --- 3. GEMINI AI KURULUMU ---
            // Buraya dikkat: Google API key buraya yazılılır
            string apiKey = "API KEY";
            string modelId = "gemini-2.5-flash";
            
            var builder = Kernel.CreateBuilder();

            // gemini servisini ekliyoruz
            builder.AddGoogleAIGeminiChatCompletion(modelId, apiKey);

            var kernel = builder.Build();

            // yapay zekaya prompt

            string prompt = $@"Sen uzman bir asistansın. Aşağıdaki metni analiz et ve bana SADECE aşağıdaki JSON formatında cevap ver. Başka hiçbir şey yazma (sohbet etme). Markdown formatı (```json) KULLANMA, direkt süslü parantez {{ ile başla.
                            İstenen JSON formatı:
                            {{
                               ""filmin_adi"": ""..."",
                               ""filmin_yapimcisi: ""..."",
                                ""konu_ozeti"": ""..."",
                                ""cikis_tarihi"": ""...""}}
                              Metin: {dosyaIcerigi}";

            // cevabı alma
            try
            {
                var sonuc = await kernel.InvokePromptAsync(prompt);

                // sonucu kullanıcıya dönme
                string gelenHamMetin = sonuc.ToString();

                
                string temizMetin = gelenHamMetin
                    .Replace("```json", "")
                    .Replace("```", "")
                    .Trim();

                // kalıba dök
                var analizSonucu = JsonSerializer.Deserialize<film_analiz>(temizMetin);

                //sonuc
                return Ok(analizSonucu);

            }
            catch (Exception ex)
            {
                
                return StatusCode(500, $"Yapay zeka hatası: {ex.Message}");
            }


        }
    }
}