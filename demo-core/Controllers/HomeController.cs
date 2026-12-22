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

        // A deployment unpacks the editor's npm package into
        // wwwroot/lib/froala-wysiwyg-editor, and then the demo uses that build.
        // Otherwise the editor is loaded from jsDelivr at the version in
        // bower.json, which the release workflows keep in step with the editor.
        // The copy committed there is an old bower install with no package.json,
        // so it is never picked.
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (System.IO.File.Exists(Path.Combine(environment.WebRootPath, "lib", "froala-wysiwyg-editor", "package.json")))
            {
                ViewData["Froala"] = Url.Content("~/lib/froala-wysiwyg-editor");
                return;
            }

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
