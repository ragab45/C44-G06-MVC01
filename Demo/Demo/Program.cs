namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Demo
            /*/
             C# MVC Notes (Demo)
Part 01 – What Is .NET

.NET Framework vs .NET Core vs .NET 5+

.NET Core is cross-platform, high performance, and open source.

.NET 5+ (latest versions) unify .NET Core + .NET Framework into a single platform.

CLR (Common Language Runtime): executes code, manages memory, handles exceptions.

BCL (Base Class Library): huge set of ready-to-use APIs (collections, I/O, LINQ, etc.).

Languages Supported: C#, VB.NET, F#.

Why .NET? Productivity, security, and scalability.

Part 02 – MVC (Model–View–Controller)

Model:

Represents business logic and data.

Can be Entity classes, ViewModels, or DTOs.

View:

UI layer written in Razor (.cshtml).

Dynamically renders HTML using model data.

Controller:

Handles incoming requests.

Coordinates between Model and View.

Advantages of MVC:

Separation of concerns.

Testability and maintainability.

Clear structure for large applications.

Part 03 – HTTP Request / Response Model

Request Lifecycle:

Client (browser/mobile) sends HTTP Request.

Request passes through Middleware pipeline.

Routing system selects the matching Controller + Action.

Action returns a Response (HTML, JSON, File, etc.).

HTTP Verbs: GET, POST, PUT, DELETE, PATCH.

Status Codes: 200 (OK), 400 (Bad Request), 404 (Not Found), 500 (Server Error).

Model Binding: Automatically maps request data (query/form/body) to C# objects.

Model Validation: DataAnnotations ensure input correctness before processing.

Part 04 – URL & Resources

Routing Basics:

Default Pattern: {controller}/{action}/{id?}

Example: /Products/Details/5 → ProductsController.Details(5).

Attribute Routing:

[Route("products")]
public class ProductsController : Controller {
    [HttpGet("{id:int}")]
    public IActionResult Details(int id) { ... }
}


Static Resources: Stored in wwwroot (CSS, JS, images).

Content Delivery: Views + Static files served together.

Part 05 – Project Deployment

Development vs Production:

Development: Detailed error pages, hot reload.

Production: Optimized, error pages hidden, logging enabled.

Deployment Options:

IIS (Windows hosting).

Kestrel + Reverse Proxy (Linux with Nginx/Apache).

Docker Containers.

Cloud (Azure, AWS, GCP).

Publish Command:

dotnet publish -c Release -o ./publish


Web.config & appsettings.json: Manage environment-specific configs.

Best Practice: Always run migrations before deploying.

Part 06 – Project Structure

Default Folders:

/Controllers → request handlers.

/Models → entities, DTOs, validation classes.

/Views → UI (Razor pages).

/wwwroot → static files (css, js, images).

Program.cs: App entry point, configures services and middleware.

Dependency Injection: Services registered and injected automatically.

Areas: Organize large apps into modules (/Areas/Admin/...).

Separation of Concerns: Keep controllers slim, push logic to Services.

📌 Tip for Demo in Visual Studio:

You can create a fresh dotnet new mvc project.

Then add comments in each file (// Notes from Part 01 … etc).

Or make a README.md inside the solution with these notes for quick reference.

تحب أجهزلك نسخة منظمة كـ Markdown file تقدر تفتحها جوه Visual Studio أو حتى PDF للعرض؟
             
             
             */
            #endregion


        }
    }
}
