using Microsoft.AspNetCore.Mvc;
using RetailPMV.Data;

namespace RetailPMV.Controllers
{
    // Endpoint rápido de administración para desarrollo local
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext db) { _db = db; }

        [HttpPost]
        [Route("/Admin/ReSeed")]
        public IActionResult ReSeed()
        {
            // SOLO para desarrollo local: recrea la BD y siembra datos
            try
            {
                _db.Database.EnsureDeleted();
                _db.Database.EnsureCreated();
                DbInitializer.Seed(_db);
                return Ok(new { message = "Re-seed completo" });
            }
            catch (System.Exception ex)
            {
                return Problem(ex.Message);
            }
        }
    }
}
