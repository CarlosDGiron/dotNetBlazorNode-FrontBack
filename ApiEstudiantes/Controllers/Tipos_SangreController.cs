using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiEstudiantes.Models;

namespace ApiEstudiantes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Tipos_SangreController : ControllerBase
    {
        private readonly Conexiones _context;

        public Tipos_SangreController(Conexiones context)
        {
            _context = context;
        }

        // GET: api/Tipos_Sangre
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tipos_sangre>>> GetTipos_sangre()
        {
            return await _context.Tipos_sangre.ToListAsync();
        }

        // GET: api/Tipos_Sangre/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Tipos_sangre>> GetTipos_sangre(int id)
        {
            var tipos_sangre = await _context.Tipos_sangre.FindAsync(id);

            if (tipos_sangre == null)
            {
                return NotFound();
            }

            return tipos_sangre;
        }

        private bool Tipos_sangreExists(int id)
        {
            return _context.Tipos_sangre.Any(e => e.id_tipo_sangre == id);
        }
    }
}
