using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace KodeKloudApp.Controllers
{
    [ApiController]
    [Route("api/[controller]/{*subpaths}")]
    public class RequestInfoController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get([FromRoute] string? subpaths = null)
        {
            var req = Request;
            var headers = req.Headers.ToDictionary(h => h.Key, h => h.Value.ToString());
            var query = req.Query.ToDictionary(q => q.Key, q => q.Value.ToString());

            var segments = string.IsNullOrEmpty(subpaths)
                ? new string[0]
                : subpaths.Split(new[] { '/' }, System.StringSplitOptions.RemoveEmptyEntries);

            var childSubpaths = new System.Collections.Generic.List<string>();
            for (int i = 0; i < segments.Length; i++)
            {
                childSubpaths.Add(string.Join('/', segments.Take(i + 1)));
            }

            var details = new
            {
                Method = req.Method,
                Scheme = req.Scheme,
                Host = req.Host.Value,
                Path = req.Path,
                QueryString = req.QueryString.Value,
                Query = query,
                Headers = headers,
                RemoteIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                SubPathRequested = subpaths,
                Segments = segments,
                ChildSubpaths = childSubpaths
            };

            return Ok(details);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromRoute] string? subpaths = null)
        {
            string body;
            using (var reader = new StreamReader(Request.Body))
            {
                body = await reader.ReadToEndAsync();
            }

            var headers = Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString());
            var query = Request.Query.ToDictionary(q => q.Key, q => q.Value.ToString());

            var segments = string.IsNullOrEmpty(subpaths)
                ? new string[0]
                : subpaths.Split(new[] { '/' }, System.StringSplitOptions.RemoveEmptyEntries);

            var childSubpaths = new System.Collections.Generic.List<string>();
            for (int i = 0; i < segments.Length; i++)
            {
                childSubpaths.Add(string.Join('/', segments.Take(i + 1)));
            }

            var details = new
            {
                Method = Request.Method,
                Scheme = Request.Scheme,
                Host = Request.Host.Value,
                Path = Request.Path,
                QueryString = Request.QueryString.Value,
                Query = query,
                Headers = headers,
                Body = body,
                RemoteIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                SubPathRequested = subpaths,
                Segments = segments,
                ChildSubpaths = childSubpaths
            };

            return Ok(details);
        }
    }
}
