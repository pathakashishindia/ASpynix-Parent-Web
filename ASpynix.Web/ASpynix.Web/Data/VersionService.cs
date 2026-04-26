using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace ASpynix.Web.Data
{
    public class VersionService
    {
        private readonly IWebHostEnvironment _env;

        public VersionService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public string GetFullVersion()
        {
            try
            {
                var filePath = Path.Combine(_env.WebRootPath, "version.json");
                if (!File.Exists(filePath)) return "v1.0.0-Base";

                var jsonString = File.ReadAllText(filePath);
                using var doc = JsonDocument.Parse(jsonString);
                var root = doc.RootElement;

                string major = root.GetProperty("Major").ToString();
                string minor = root.GetProperty("Minor").ToString();
                string patch = root.GetProperty("Patch").ToString();
                string build = root.GetProperty("Build").GetString() ?? "Alpha"; // Fixed null warning

                return $"v{major}.{minor}.{patch}-{build}";
            }
            catch
            {
                return "v1.0.0-Error";
            }
        }
    }
}