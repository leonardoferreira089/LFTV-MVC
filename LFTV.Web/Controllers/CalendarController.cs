using LFTV.Application.DTOs;
using LFTV.Application.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace LFTV.Web.Controllers
{
    public class CalendarController : Controller
    {
        private readonly IProgrammeService _programmeService;

        public CalendarController(IProgrammeService programmeService)
        {
            _programmeService = programmeService;
        }

        public async Task<IActionResult> Index()
        {
            var programmes = await _programmeService.GetAllAsync();
            var groupedProgrammes = programmes.GroupBy(p => p.Jour)
                                             .ToDictionary(g => g.Key, g => g.OrderBy(p => p.HeureDebut).ToList());

            ViewBag.GroupedProgrammes = groupedProgrammes;
            return View();
        }
    }
}