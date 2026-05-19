using System.ComponentModel.DataAnnotations;

namespace BitkiHastalikTakip.Api.Models
{
    // Sistemde takip edilen bitki türlerini temsil eder.
    public class Bitki
    {
        // Bitki için benzersiz kimlik numarasıdır.
        public int Id { get; set; }

        // Bitki adı: Buğday, Domates, Mısır, Biber gibi.
        [Required]
        [MaxLength(100)]
        public string Ad { get; set; } = string.Empty;

        // Bir bitkinin birden fazla hastalığı olabilir.
        public List<Hastalik> Hastaliklar { get; set; } = new();

        // Bu bitkiyle ilişkili vaka kayıtlarıdır.
        public List<DiseaseCase> DiseaseCases { get; set; } = new();
    }
}