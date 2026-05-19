using BitkiHastalikTakip.Api.Data;
using BitkiHastalikTakip.Api.Dtos;
using BitkiHastalikTakip.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BitkiHastalikTakip.Api.Controllers
{
    // Hastalık vakaları için listeleme, ekleme, güncelleme ve silme endpointlerini yönetir.
    [Route("api/[controller]")]
    [ApiController]
    public class DiseaseCasesController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Veritabanı bağlantısı dependency injection ile alınır.
        public DiseaseCasesController(AppDbContext context)
        {
            _context = context;
        }

        // Tüm hastalık vakalarını bitki ve hastalık bilgileriyle listeler.
        // GET: api/diseasecases
        [HttpGet]
        public async Task<IActionResult> GetDiseaseCases()
        {
            var cases = await _context.DiseaseCases
                .Include(v => v.Bitki)
                .Include(v => v.Hastalik)
                .OrderByDescending(v => v.CreatedDate)
                .Select(v => new
                {
                    v.Id,
                    BitkiId = v.BitkiId,
                    BitkiAdi = v.Bitki != null ? v.Bitki.Ad : "",
                    HastalikId = v.HastalikId,
                    HastalikAdi = v.Hastalik != null ? v.Hastalik.Ad : "",
                    v.SymptomDescription,
                    v.RiskLevel,
                    v.Location,
                    v.RecommendedAction,
                    v.AiConfidence,
                    v.CreatedDate
                })
                .ToListAsync();

            return Ok(cases);
        }

        // Id değerine göre tek bir hastalık vakasını getirir.
        // GET: api/diseasecases/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDiseaseCase(int id)
        {
            var diseaseCase = await _context.DiseaseCases
                .Include(v => v.Bitki)
                .Include(v => v.Hastalik)
                .Where(v => v.Id == id)
                .Select(v => new
                {
                    v.Id,
                    BitkiId = v.BitkiId,
                    BitkiAdi = v.Bitki != null ? v.Bitki.Ad : "",
                    HastalikId = v.HastalikId,
                    HastalikAdi = v.Hastalik != null ? v.Hastalik.Ad : "",
                    v.SymptomDescription,
                    v.RiskLevel,
                    v.Location,
                    v.RecommendedAction,
                    v.AiConfidence,
                    v.CreatedDate
                })
                .FirstOrDefaultAsync();

            if (diseaseCase == null)
            {
                return NotFound(new { message = "Hastalık vakası bulunamadı." });
            }

            return Ok(diseaseCase);
        }

        // Yeni hastalık vakası ekler.
        // POST: api/diseasecases
        [HttpPost]
        public async Task<IActionResult> CreateDiseaseCase(DiseaseCaseCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var bitkiVarMi = await _context.Bitkiler.AnyAsync(b => b.Id == dto.BitkiId);

            if (!bitkiVarMi)
            {
                return BadRequest(new { message = "Seçilen bitki bulunamadı." });
            }

            var hastalik = await _context.Hastaliklar
                .FirstOrDefaultAsync(h => h.Id == dto.HastalikId);

            if (hastalik == null)
            {
                return BadRequest(new { message = "Seçilen hastalık bulunamadı." });
            }

            // Hastalığın seçilen bitkiye ait olup olmadığı kontrol edilir.
            if (hastalik.BitkiId != dto.BitkiId)
            {
                return BadRequest(new { message = "Seçilen hastalık bu bitkiye ait değildir." });
            }

            var diseaseCase = new DiseaseCase
            {
                BitkiId = dto.BitkiId,
                HastalikId = dto.HastalikId,
                SymptomDescription = dto.SymptomDescription,
                RiskLevel = dto.RiskLevel,
                Location = dto.Location,
                RecommendedAction = dto.RecommendedAction,
                AiConfidence = dto.AiConfidence,
                CreatedDate = DateTime.Now
            };

            _context.DiseaseCases.Add(diseaseCase);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDiseaseCase), new { id = diseaseCase.Id }, diseaseCase);
        }

        // Mevcut hastalık vakasını günceller.
        // PUT: api/diseasecases/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDiseaseCase(int id, DiseaseCaseUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var diseaseCase = await _context.DiseaseCases.FindAsync(id);

            if (diseaseCase == null)
            {
                return NotFound(new { message = "Güncellenecek hastalık vakası bulunamadı." });
            }

            var bitkiVarMi = await _context.Bitkiler.AnyAsync(b => b.Id == dto.BitkiId);

            if (!bitkiVarMi)
            {
                return BadRequest(new { message = "Seçilen bitki bulunamadı." });
            }

            var hastalik = await _context.Hastaliklar
                .FirstOrDefaultAsync(h => h.Id == dto.HastalikId);

            if (hastalik == null)
            {
                return BadRequest(new { message = "Seçilen hastalık bulunamadı." });
            }

            // Güncellemede de hastalık-bitki uyumu kontrol edilir.
            if (hastalik.BitkiId != dto.BitkiId)
            {
                return BadRequest(new { message = "Seçilen hastalık bu bitkiye ait değildir." });
            }

            diseaseCase.BitkiId = dto.BitkiId;
            diseaseCase.HastalikId = dto.HastalikId;
            diseaseCase.SymptomDescription = dto.SymptomDescription;
            diseaseCase.RiskLevel = dto.RiskLevel;
            diseaseCase.Location = dto.Location;
            diseaseCase.RecommendedAction = dto.RecommendedAction;
            diseaseCase.AiConfidence = dto.AiConfidence;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Hastalık vakasını siler.
        // DELETE: api/diseasecases/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDiseaseCase(int id)
        {
            var diseaseCase = await _context.DiseaseCases.FindAsync(id);

            if (diseaseCase == null)
            {
                return NotFound(new { message = "Silinecek hastalık vakası bulunamadı." });
            }

            _context.DiseaseCases.Remove(diseaseCase);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}