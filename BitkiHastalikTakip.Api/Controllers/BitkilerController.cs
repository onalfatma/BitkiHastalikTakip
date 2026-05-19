using BitkiHastalikTakip.Api.Data;
using BitkiHastalikTakip.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BitkiHastalikTakip.Api.Controllers
{
    // Bitki kayıtları için API endpointlerini yönetir.
    [Route("api/[controller]")]
    [ApiController]
    public class BitkilerController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Veritabanı bağlantısı dependency injection ile alınır.
        public BitkilerController(AppDbContext context)
        {
            _context = context;
        }

        // Tüm bitkileri listeler.
        // GET: api/bitkiler
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bitki>>> GetBitkiler()
        {
            var bitkiler = await _context.Bitkiler
                .OrderBy(b => b.Ad)
                .ToListAsync();

            return Ok(bitkiler);
        }

        // Id değerine göre tek bir bitki getirir.
        // GET: api/bitkiler/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Bitki>> GetBitki(int id)
        {
            var bitki = await _context.Bitkiler.FindAsync(id);

            if (bitki == null)
            {
                return NotFound(new { message = "Bitki kaydı bulunamadı." });
            }

            return Ok(bitki);
        }

        // Yeni bitki ekler.
        // POST: api/bitkiler
        [HttpPost]
        public async Task<ActionResult<Bitki>> CreateBitki(Bitki bitki)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Bitkiler.Add(bitki);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBitki), new { id = bitki.Id }, bitki);
        }
    }
}