using System;
using System.Collections.Generic;

namespace BitkiHastalikTakip.Web.Models
{
    public class BitkiDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
    }

    public class HastalikDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public int BitkiId { get; set; }
        public string? BitkiAdi { get; set; }
    }

    public class VakaDto
    {
        public int Id { get; set; }

        public int BitkiId { get; set; }
        public string BitkiAdi { get; set; } = string.Empty;

        public int HastalikId { get; set; }
        public string HastalikAdi { get; set; } = string.Empty;

        public string SymptomDescription { get; set; } = string.Empty;
        public string RiskLevel { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string RecommendedAction { get; set; } = string.Empty;

        public int AiConfidence { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class DashboardDto
    {
        public int ToplamVakaSayisi { get; set; }
        public int YuksekRiskliVakaSayisi { get; set; }
        public int KayitliBitkiSayisi { get; set; }
        public double OrtalamaAiGuvenOrani { get; set; }

        public List<VakaDto> SonVakalar { get; set; } = new();

        public List<string> RiskEtiketleri { get; set; } = new();

        public List<int> RiskSayilari { get; set; } = new();
    }

    // Yeni vaka ekleme ve vaka güncelleme formlarında kullanılacak veri modelidir.
    public class VakaFormDto
    {
        public int BitkiId { get; set; }

        public int HastalikId { get; set; }

        public string SymptomDescription { get; set; } = string.Empty;

        public string RiskLevel { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string RecommendedAction { get; set; } = string.Empty;

        public int AiConfidence { get; set; }
    }
}