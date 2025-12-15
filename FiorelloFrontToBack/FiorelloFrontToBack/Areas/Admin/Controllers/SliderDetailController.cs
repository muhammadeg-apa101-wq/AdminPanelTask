using FiorelloFrontToBack.Data;
using FiorelloFrontToBack.Models;
using FiorelloFrontToBack.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FiorelloFrontToBack.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderDetailController : Controller
    {
        private readonly AppDbContext _context;

        public SliderDetailController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sliderDetail = await _context.SliderDetails.FirstOrDefaultAsync(m => !m.IsDeleted);

            var homeVM = new HomeVM
            {
                SliderDetail = sliderDetail,
            };

            return View(homeVM);
        }
    }
}
