using System;

namespace ApiTesterApp.Models
{
    public class SavedRequest
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserLogin { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Method { get; set; } = "GET";
        public string Url { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public DateTime SavedAt { get; set; } = DateTime.Now;
    }
}