using Microsoft.Win32; // Dosya seçme penceresi için gerekli
using System.IO;       // Dosya okuma işlemleri için
using System.Net.Http; // İnternet/API bağlantısı için
using System.Net.Http.Json; // JSON verilerini okumak için
using System.Windows;  // WPF temel özellikleri için

namespace GeminiChatMasaüstü
{
    // API'den gelen cevap formatı (Senin backend yapına uygun)
    public class FilmAnalizSonucu
    {
        public string filmin_adi { get; set; }
        public string filmin_yapimcisi { get; set; }
        public string konu_ozeti { get; set; }
        public string cikis_tarihi { get; set; }
    }

    public partial class MainWindow : Window
    {
        // Seçilen dosyanın yolunu hafızada tutmak için değişken
        private string secilenDosyaYolu = "";

        public MainWindow()
        {
            InitializeComponent();
        }

        // 1. DOSYA SEÇ BUTONU
        private void btnDosyaSec_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Metin Dosyaları (*.txt)|*.txt"; // Sadece txt dosyalarını görsün

            if (openFileDialog.ShowDialog() == true)
            {
                secilenDosyaYolu = openFileDialog.FileName;

                // Seçilen dosya ismini ekrandaki yazıya (txtDosyaYolu) yazdıralım
                // Path.GetFileName sadece dosya adını alır (örn: film.txt), uzun yolu almaz.
                txtDosyaYolu.Text = System.IO.Path.GetFileName(secilenDosyaYolu);
                txtDosyaYolu.Foreground = System.Windows.Media.Brushes.Black; // Yazı rengini koyulaştıralım
            }
        }
        // SÜRÜKLE BIRAK İŞLEMİ İÇİN BU METODU EKLE
        private void Border_Drop(object sender, DragEventArgs e)
        {
            // 1. Bırakılan şey bir dosya mı kontrol et
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // 2. Dosyaların yollarını al (Dizi olarak gelir)
                string[] dosyalar = (string[])e.Data.GetData(DataFormats.FileDrop);

                // 3. Sadece ilk dosyayı alalım
                string dosya = dosyalar[0];

                // 4. Sadece .txt dosyası mı diye kontrol et
                if (System.IO.Path.GetExtension(dosya).ToLower() == ".txt")
                {
                    // Dosyayı hafızaya al
                    secilenDosyaYolu = dosya;

                    // Ekrana yaz
                    txtDosyaYolu.Text = System.IO.Path.GetFileName(dosya);
                    txtDosyaYolu.Foreground = System.Windows.Media.Brushes.Black;

                    // Kullanıcıya küçük bir bilgi ver (İstersen silebilirsin)
                    // MessageBox.Show("Dosya başarıyla alındı!"); 
                }
                else
                {
                    MessageBox.Show("Lütfen sadece .txt dosyası sürükleyin!", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // 2. ANALİZ ET BUTONU
        private async void btnAnalizEt_Click(object sender, RoutedEventArgs e)
        {
            // Önce dosya seçilmiş mi kontrol edelim
            if (string.IsNullOrEmpty(secilenDosyaYolu))
            {
                MessageBox.Show("Lütfen önce bir dosya seçin!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Butonu kilitleyelim ki kullanıcı üst üste basmasın
            btnAnalizEt.Content = "⏳ Analiz Ediliyor...";
            btnAnalizEt.IsEnabled = false;
            prgLoading.Visibility = Visibility.Visible;

            try
            {
                // BURAYA DİKKAT: Senin API adresin. (Port numarası değişirse burayı güncelle)
                string apiUrl = "https://localhost:7046/api/txt/analyze-file";

                using (var client = new HttpClient())
                using (var form = new MultipartFormDataContent())
                {
                    var fileBytes = File.ReadAllBytes(secilenDosyaYolu);
                    var fileContent = new ByteArrayContent(fileBytes);

                    form.Add(fileContent, "file", System.IO.Path.GetFileName(secilenDosyaYolu));

                    // API'ye isteği gönder
                    var response = await client.PostAsync(apiUrl, form);

                    if (response.IsSuccessStatusCode)
                    {
                        // Sonucu al ve ekrana yaz
                        var sonuc = await response.Content.ReadFromJsonAsync<FilmAnalizSonucu>();

                        if (sonuc != null)
                        {
                            lblFilmAdi.Text = sonuc.filmin_adi;
                            lblYapimci.Text = sonuc.filmin_yapimcisi;
                            lblTarih.Text = sonuc.cikis_tarihi;
                            lblOzet.Text = sonuc.konu_ozeti;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Sunucudan hata döndü. API çalışıyor mu?", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir bağlantı hatası oluştu: {ex.Message}", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // İşlem bitince (başarılı veya hatalı) butonu eski haline getir
                btnAnalizEt.Content = "🚀 Yapay Zekaya Gönder ve Analiz Et";
                btnAnalizEt.IsEnabled = true;
                prgLoading.Visibility = Visibility.Collapsed;
            }
        }
    }
}