using System.ComponentModel.DataAnnotations;

namespace BitkiHastalikTakip.Api.Models
{
    // Sisteme eklenen bitki hastalık vaka kayıtlarını temsil eder.
    public class DiseaseCase
    {
        // Vaka için benzersiz kimlik numarasıdır.
        public int Id { get; set; }

        // Vakanın ilişkili olduğu bitki bilgisidir.
        [Required]
        public int BitkiId { get; set; }

        // Bitki tablosu ile kurulan ilişki alanıdır.
        public Bitki? Bitki { get; set; }

        // Vakanın ilişkili olduğu hastalık bilgisidir.
        [Required]
        public int HastalikId { get; set; }

        // Hastalık tablosu ile kurulan ilişki alanıdır.
        public Hastalik? Hastalik { get; set; }

        // Kullanıcının veya uzmanın gözlemlediği belirtiler.
        [Required]
        [MaxLength(500)]
        public string SymptomDescription { get; set; } = string.Empty;

        // Hastalığın risk seviyesi: Düşük, Orta, Yüksek veya Kritik.
        [Required]
        [MaxLength(50)]
        public string RiskLevel { get; set; } = string.Empty;

        // Vakanın görüldüğü şehir veya bölge bilgisi.
        [Required]
        [MaxLength(100)]
        public string Location { get; set; } = string.Empty;

        // Hastalık için önerilen müdahale veya takip adımı.
        [Required]
        [MaxLength(700)]
        public string RecommendedAction { get; set; } = string.Empty;

        // Yapay zekâ analiz güven oranı gibi gösterilecek yüzdelik değer.
        [Range(0, 100)]
        public int AiConfidence { get; set; }

        // Kaydın sisteme eklendiği tarih.
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}