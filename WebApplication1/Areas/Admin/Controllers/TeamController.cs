using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class TeamController : Controller
    {
        private readonly AppDbContext _context;
        public TeamController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var datas = await _context.Teams.ToListAsync();
            return View(datas);
        }
        [HttpGet]

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Team model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _context.Teams.AddAsync(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }

        [HttpPost]

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
                return BadRequest();
            var data = await _context.Teams.FindAsync(id.Value);
            if (data is null)
                return NotFound();

            _context.Teams.Remove(data);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }

        [HttpGet]

        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null)
                return BadRequest();
            var data = await _context.Teams.FindAsync(id.Value);
            if (data is null)
                return NotFound();
            return View(data);
        }

        [HttpGet]

        public async Task<IActionResult> Update(int? id)
        {
            if (id is null)
                return BadRequest();
            var data = await _context.Teams.FindAsync(id.Value);
            if (data is null)
                return NotFound();

            return View(new Team { Image = data.Image, Job = data.Job, Name = data.Name, Description = data.Description });
        }

        [HttpPost]

        public async Task<IActionResult> Update(int? id,Team model)
        {
            if (!ModelState.IsValid)
                return View(model);
            if (id is null)
                return BadRequest();
            var data = await _context.Teams.FindAsync(id.Value);
            if (data is null)
                return NotFound();

            data.Image = model.Image;
            data.Job = model.Job;
            data.Name = model.Name;
            data.Description = model.Description;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");


        }
    }
}
