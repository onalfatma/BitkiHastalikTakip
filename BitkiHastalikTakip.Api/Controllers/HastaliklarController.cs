using BitkiHastalikTakip.Api.Data;
using BitkiHastalikTakip.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BitkiHastalikTakip.Api.Controllers
{
    // Bitkilere bağlı hastalık türleri için API endpointlerini yönetir.
    [Route("api/[controller]")]
    [ApiController]
    public class HastaliklarController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Veritabanı bağlantısı dependency injection ile alınır.
        public HastaliklarController(AppDbContext context)
        {
            _context = context;
        }

        // Tüm hastalıkları, bağlı olduğu bitki adıyla birlikte listeler.
        // GET: api/hastaliklar
        [HttpGet]
        public async Task<IActionResult> GetHastaliklar()
        {
            var hastaliklar = await _context.Hastaliklar
                .Include(h => h.Bitki)
                .OrderBy(h => h.Ad)
                .Select(h => new
                {
                    h.Id,
                    h.Ad,
                    h.BitkiId,
                    BitkiAdi = h.Bitki != null ? h.Bitki.Ad : ""
                })
                .ToListAsync();

            return Ok(hastaliklar);
        }

        // Id değerine göre tek bir hastalık kaydı getirir.
        // GET: api/hastaliklar/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHastalik(int id)
        {
            var hastalik = await _context.Hastaliklar
                .Include(h => h.Bitki)
                .Where(h => h.Id == id)
                .Select(h => new
                {
                    h.Id,
                    h.Ad,
                    h.BitkiId,
                    BitkiAdi = h.Bitki != null ? h.Bitki.Ad : ""
                })
                .FirstOrDefaultAsync();

            if (hastalik == null)
            {
                return NotFound(new { message = "Hastalık kaydı bulunamadı." });
            }

            return Ok(hastalik);
        }

        // Seçilen bitkiye ait hastalıkları listeler.
        // GET: api/hastaliklar/bitkiye-gore/1
        [HttpGet("bitkiye-gore/{bitkiId}")]
        public async Task<IActionResult> GetHastaliklarByBitki(int bitkiId)
        {
            var hastaliklar = await _context.Hastaliklar
                .Where(h => h.BitkiId == bitkiId)
                .OrderBy(h => h.Ad)
                .Select(h => new
                {
                    h.Id,
                    h.Ad,
                    h.BitkiId
                })
                .ToListAsync();

            return Ok(hastaliklar);
        }

        // Yeni hastalık türü ekler.
        // POST: api/hastaliklar
        [HttpPost]
        public async Task<IActionResult> CreateHastalik(Hastalik hastalik)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var bitkiVarMi = await _context.Bitkiler.AnyAsync(b => b.Id == hastalik.BitkiId);

            if (!bitkiVarMi)
            {
                return BadRequest(new { message = "Seçilen bitki bulunamadı." });
            }

            var yeniHastalik = new Hastalik
            {
                Ad = hastalik.Ad,
                BitkiId = hastalik.BitkiId
            };

            _context.Hastaliklar.Add(yeniHastalik);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetHastalik), new { id = yeniHastalik.Id }, new
            {
                yeniHastalik.Id,
                yeniHastalik.Ad,
                yeniHastalik.BitkiId
            });
        }
    }
}