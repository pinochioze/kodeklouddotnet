using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace KodeKloudApp.Controllers
{
    [ApiController]
    [Route("api/[controller]/{*subpaths}")]
    public class RequestInfoController : ControllerBase
    {
        private readonly ILogger<RequestInfoController> _logger;

        public RequestInfoController(ILogger<RequestInfoController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Get([FromRoute] string? subpaths = null)
        {
            _logger.LogInformation("GET request received - Path: {Path}, SubPaths: {SubPaths}", Request.Path, subpaths);
            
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

            _logger.LogInformation("GET response - Method: {Method}, Path: {Path}, RemoteIP: {RemoteIP}", req.Method, req.Path, HttpContext.Connection.RemoteIpAddress);
            return Ok(details);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromRoute] string? subpaths = null)
        {
            _logger.LogInformation("POST request received - Path: {Path}, SubPaths: {SubPaths}", Request.Path, subpaths);
            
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

            _logger.LogInformation("POST response - Method: {Method}, Path: {Path}, RemoteIP: {RemoteIP}, BodyLength: {BodyLength}", Request.Method, Request.Path, HttpContext.Connection.RemoteIpAddress, body.Length);
            return Ok(details);
        }
    }
}
