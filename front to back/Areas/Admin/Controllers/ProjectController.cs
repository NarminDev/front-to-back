using front_to_back.Areas.Admin.Models;
using front_to_back.DAL;
using Microsoft.AspNetCore.Mvc;

namespace front_to_back.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectController : Controller
    {
        private readonly AppDbContext _context;

        public ProjectController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Project project)
        {
            if (ModelState.IsValid)
            {
                _context.Projects.Add(project); 
                _context.SaveChanges();         
                return RedirectToAction("Index"); 
            }
            return View(project);
        }

        public IActionResult Index()
        {
            var projects = _context.Projects.ToList();

            return View(projects);
        }
    }
}
