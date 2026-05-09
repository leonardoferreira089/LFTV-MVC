using LFTV.Application.DTOs;
using LFTV.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LFTV.Web.Controllers
{
    public class ProgrammeController : Controller
    {
        private readonly IProgrammeService _programmeService;

        public ProgrammeController(IProgrammeService programmeService)
        {
            _programmeService = programmeService;
        }

        // GET: Programme
        public async Task<IActionResult> Index()
        {
            var programmes = await _programmeService.GetAllAsync();
            return View(programmes);
        }

        // GET: Programme/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var programme = await _programmeService.GetByIdAsync(id);
            if (programme == null)
            {
                return NotFound();
            }
            return View(programme);
        }

        // GET: Programme/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Programme/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProgrammeDto programmeDto)
        {
            if (ModelState.IsValid)
            {
                await _programmeService.AddAsync(programmeDto);
                return RedirectToAction(nameof(Index));
            }
            return View(programmeDto);
        }

        // GET: Programme/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var programme = await _programmeService.GetByIdAsync(id);
            if (programme == null)
            {
                return NotFound();
            }
            return View(programme);
        }

        // POST: Programme/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProgrammeDto programmeDto)
        {
            if (id != programmeDto.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _programmeService.UpdateAsync(programmeDto);
                return RedirectToAction(nameof(Index));
            }
            return View(programmeDto);
        }

        // GET: Programme/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var programme = await _programmeService.GetByIdAsync(id);
            if (programme == null)
            {
                return NotFound();
            }
            return View(programme);
        }

        // POST: Programme/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _programmeService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}