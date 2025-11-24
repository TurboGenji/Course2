using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using lab8.Models;
using lab8.Filters;

namespace lab8.Controllers
{
    public class CelebritiesController : Controller
    {
        private readonly ILogger<CelebritiesController> _logger;
        private readonly IConfiguration _configuration;
        public List<Celebrity> celebrities { get; private set; }

        public CelebritiesController(ILogger<CelebritiesController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            string connstr = _configuration["Celebrities:connectionString"];
            var repo = new Repository(connstr);
            celebrities = repo.GetAllCelebrities();
            return View(celebrities);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [HttpGet]
        public IActionResult NewHumanForm()
        {
            return View();
        }

        [HttpPost]
        public IActionResult NewHumanForm(Celebrity celebrity)
        {
            return View("ConfirmCelebrity", celebrity);
        }
        [HttpPost]
        public IActionResult AddCelebrity(Celebrity celebrity)
        {
            string connstr = _configuration["Celebrities:connectionString"];
            var repo = new Repository(connstr);
            repo.AddCelebrity(celebrity);
            return RedirectToAction("Index");
        }
        [ServiceFilter<InfoAsyncActionFilter>]
        [HttpGet]
        public IActionResult Human(int id)
        {
            string connstr = _configuration["Celebrities:connectionString"];
            var repo = new Repository(connstr);
            ViewBag.wiki = HttpContext.Items["WIKI"];
            return View(repo.GetCelebrityById(id));
        }
        [HttpPost]
        public IActionResult Human(int id, string action)
        {
            switch (action)
            {
                case "edit":
                    return RedirectToAction("EditCelebrity", new { id = id });
                case "delete":
                    return RedirectToAction("DeleteCelebrity", new { id = id });
                default: return View();
            }
        }
        [HttpGet]
        public IActionResult EditCelebrity(int id)
        {
            string connstr = _configuration["Celebrities:connectionString"];
            var repo = new Repository(connstr);
            ViewBag.celebrity = repo.GetCelebrityById(id);
            return View();
        }
        [HttpPost]
        public IActionResult EditCelebrity(Celebrity celebrity)
        {
            string connstr = _configuration["Celebrities:connectionString"];
            var repo = new Repository(connstr);
            repo.UpdCelebrity(celebrity.Id, celebrity);
            return RedirectToAction("Human", new { id = celebrity.Id });
        }

        [HttpGet]
        public IActionResult DeleteCelebrity(int id)
        {
            string connstr = _configuration["Celebrities:connectionString"];
            var repo = new Repository(connstr);
            ViewBag.celebrity = repo.GetCelebrityById(id);
            return View();
        }
        [HttpPost]
        [ActionName("DeleteCelebrity")]
        public IActionResult DeleteCelebrityPost(int Id)
        {
            string connstr = _configuration["Celebrities:connectionString"];
            var repo = new Repository(connstr);
            repo.DelCelebrity(Id);
            return RedirectToAction("Index");
        }

    }
}