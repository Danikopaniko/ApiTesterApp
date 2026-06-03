using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiTesterApp.Models
{
    public class Request
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CollectionId { get; set; } // Зв'язок з колекцією
        public string Name { get; set; } = string.Empty;
        public string Method { get; set; } = "GET"; // GET, POST, PUT, DELETE, PATCH
        public string Url { get; set; } = string.Empty;
        public string HeadersJson { get; set; } = "{}"; // Заголовки у форматі JSON
        public string Body { get; set; } = string.Empty;
        public string AuthType { get; set; } = "None"; // None, Basic, Bearer
        public string AuthData { get; set; } = string.Empty;
    }
}