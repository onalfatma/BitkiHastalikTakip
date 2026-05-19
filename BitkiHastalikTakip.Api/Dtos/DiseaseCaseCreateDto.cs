using System.ComponentModel.DataAnnotations;

namespace BitkiHastalikTakip.Api.Dtos
{
    // Yeni hastalık vakası eklerken API'ye gönderilecek veri modelidir.
    public class DiseaseCaseCreateDto
    {
        // Seçilen bitkinin Id değeridir.
        [Required]
        public int BitkiId { get; set; }

        // Seçilen hastalığın Id değeridir.
        [Required]
        public int HastalikId { get; set; }

        // Hastalık belirtilerinin açıklamasıdır.
        [Required]
        [MaxLength(500)]
        public string SymptomDescription { get; set; } = string.Empty;

        // Risk seviyesi: Düşük, Orta, Yüksek veya Kritik.
        [Required]
        [MaxLength(50)]
        public string RiskLevel { get; set; } = string.Empty;

        // Vakanın görüldüğü konum bilgisidir.
        [Required]
        [MaxLength(100)]
        public string Location { get; set; } = string.Empty;

        // Sistem veya uzman tarafından önerilen müdahale bilgisidir.
        [Required]
        [MaxLength(700)]
        public string RecommendedAction { get; set; } = string.Empty;

        // AI analiz güven oranı 0 ile 100 arasında olmalıdır.
        [Range(0, 100)]
        public int AiConfidence { get; set; }
    }
}