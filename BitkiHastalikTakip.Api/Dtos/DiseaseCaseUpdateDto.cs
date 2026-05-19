using System.ComponentModel.DataAnnotations;

namespace BitkiHastalikTakip.Api.Dtos
{
    // Mevcut hastalık vakasını güncellerken API'ye gönderilecek veri modelidir.
    public class DiseaseCaseUpdateDto
    {
        // Güncellenecek bitkinin Id değeridir.
        [Required]
        public int BitkiId { get; set; }

        // Güncellenecek hastalığın Id değeridir.
        [Required]
        public int HastalikId { get; set; }

        // Güncellenen belirti açıklamasıdır.
        [Required]
        [MaxLength(500)]
        public string SymptomDescription { get; set; } = string.Empty;

        // Güncellenen risk seviyesi: Düşük, Orta, Yüksek veya Kritik.
        [Required]
        [MaxLength(50)]
        public string RiskLevel { get; set; } = string.Empty;

        // Güncellenen konum bilgisidir.
        [Required]
        [MaxLength(100)]
        public string Location { get; set; } = string.Empty;

        // Güncellenen önerilen müdahale bilgisidir.
        [Required]
        [MaxLength(700)]
        public string RecommendedAction { get; set; } = string.Empty;

        // AI analiz güven oranı 0 ile 100 arasında olmalıdır.
        [Range(0, 100)]
        public int AiConfidence { get; set; }
    }
}