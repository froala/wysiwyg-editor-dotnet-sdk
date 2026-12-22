using System.IO;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace demo.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment environment;

        public HomeController(IWebHostEnvironment environment)
        {
            this.environment = environment;
        }

        // The editor is loaded from jsDelivr at the version in bower.json,
        // which the release workflows keep in step with the editor.
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string bower = Path.Combine(environment.ContentRootPath, "bower.json");
            using JsonDocument json = JsonDocument.Parse(System.IO.File.ReadAllText(bower));
            string version = json.RootElement.GetProperty("dependencies").GetProperty("froala-wysiwyg-editor").GetString();
            ViewData["Froala"] = "https://cdn.jsdelivr.net/npm/froala-editor@" + version;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
