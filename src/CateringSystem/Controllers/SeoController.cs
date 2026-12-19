using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace CateringSystem.Controllers;

public class SeoController : Controller
{
    [HttpGet("/robots.txt")]
    [ResponseCache(Duration = 3600)]
    public IActionResult Robots()
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var content = $"User-agent: *\nAllow: /\nDisallow: /Admin/\nDisallow: /Account/\nSitemap: {baseUrl}/sitemap.xml\n";
        return Content(content, "text/plain", Encoding.UTF8);
    }

    [HttpGet("/sitemap.xml")]
    [ResponseCache(Duration = 3600)]
    public IActionResult Sitemap()
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        string[] paths =
        [
            "/",
            "/Home/About",
            "/Home/Services",
            "/Home/Menu",
            "/Home/Packages",
            "/Home/Gallery",
            "/Booking/Create",
            "/Booking/Track",
            "/Contact"
        ];

        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");
        foreach (var path in paths)
        {
            sb.AppendLine($"  <url><loc>{baseUrl}{path}</loc></url>");
        }
        sb.AppendLine("</urlset>");

        return Content(sb.ToString(), "application/xml", Encoding.UTF8);
    }
}
