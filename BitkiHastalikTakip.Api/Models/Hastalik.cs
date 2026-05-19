using System.ComponentModel.DataAnnotations;

namespace BitkiHastalikTakip.Api.Models
{
    // Bitkilere bağlı hastalık türlerini temsil eder.
    public class Hastalik
    {
        // Hastalık için benzersiz kimlik numarasıdır.
        public int Id { get; set; }

        // Hastalık adı: Sarı Pas, Septoria, Erken Yanıklık gibi.
        [Required]
        [MaxLength(150)]
        public string Ad { get; set; } = string.Empty;

        // Bu hastalığın hangi bitkiye ait olduğunu tutar.
        public int BitkiId { get; set; }

        // Hastalık ile bitki arasındaki ilişkiyi temsil eder.
        public Bitki? Bitki { get; set; }
    }
}