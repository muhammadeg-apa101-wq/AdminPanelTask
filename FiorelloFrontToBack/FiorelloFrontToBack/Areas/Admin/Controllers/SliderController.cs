using FiorelloFrontToBack.Data;
using FiorelloFrontToBack.Models;
using FiorelloFrontToBack.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FiorelloFrontToBack.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;



        public async Task<IActionResult> Index()
        {
            var sliders = await _context.Sliders.Where(s => !s.IsDeleted).ToListAsync();

            var homeVM = new HomeVM
            {
                Sliders = sliders,
            };

            return View(homeVM);
        }
    }
}
