using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBloodAPI.Models;

namespace SmartBloodAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonorsController : ControllerBase
    {
        private readonly BloodDbContext _context;

        public DonorsController(BloodDbContext context)
        {
            _context = context;
        }


        // GET: api/donors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Donor>>> GetDonors()
        {
            return await _context.Donors.ToListAsync();
        }


        // GET: api/donors/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Donor>> GetDonor(int id)
        {
            var donor = await _context.Donors
                .FindAsync(id);

            if (donor == null)
            {
                return NotFound();
            }

            return donor;
        }


        // POST: api/donors
        [HttpPost]
        public async Task<ActionResult<Donor>> CreateDonor(Donor donor)
        {
            donor.CreatedAt = DateTime.Now;

            _context.Donors.Add(donor);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetDonor),
                new { id = donor.DonorId },
                donor
            );
        }


        // PUT: api/donors/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDonor(
            int id,
            Donor donor)
        {
            if (id != donor.DonorId)
            {
                return BadRequest();
            }

            _context.Entry(donor).State =
                EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DonorExists(id))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }


        // DELETE: api/donors/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDonor(int id)
        {
            var donor = await _context.Donors
                .FindAsync(id);

            if (donor == null)
            {
                return NotFound();
            }

            _context.Donors.Remove(donor);

            await _context.SaveChangesAsync();

            return NoContent();
        }


        private bool DonorExists(int id)
        {
            return _context.Donors
                .Any(e => e.DonorId == id);
        }
    }
}
