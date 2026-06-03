using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiTesterApp.Models
{
    public class Response
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid RequestId { get; set; } // Зв'язок із запитом
        public int StatusCode { get; set; }
        public string HeadersJson { get; set; } = "{}";
        public string Body { get; set; } = string.Empty;
        public long ResponseTimeMs { get; set; } // Час відповіді в мілісекундах
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
