using LFTV.Application.DTOs;
using LFTV.Application.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LFTV.Web.Controllers
{
    public class EmissionController : Controller
    {
        private readonly IEmissionService _emissionService;

        public EmissionController(IEmissionService emissionService)
        {
            _emissionService = emissionService;
        }

        // GET: Emission
        public async Task<IActionResult> Index()
        {
            var emissions = await _emissionService.GetAllAsync();
            return View(emissions);
        }

        // GET: Emission/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Emission/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmissionDto emissionDto)
        {
            if (ModelState.IsValid)
            {
                await _emissionService.AddAsync(emissionDto);
                return RedirectToAction(nameof(Index));
            }
            return View(emissionDto);
        }

        // GET: Emission/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var emission = await _emissionService.GetByIdAsync(id);
            if (emission == null)
            {
                return NotFound();
            }
            return View(emission);
        }

        // POST: Emission/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmissionDto emissionDto)
        {
            if (id != emissionDto.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _emissionService.UpdateAsync(emissionDto);
                return RedirectToAction(nameof(Index));
            }
            return View(emissionDto);
        }

        // GET: Emission/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var emission = await _emissionService.GetByIdAsync(id);
            if (emission == null)
            {
                return NotFound();
            }
            return View(emission);
        }

        // POST: Emission/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _emissionService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}