using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ApiTesterApp.Services
{
    public class HttpResponseData
    {
        public string Body { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public string StatusDescription { get; set; } = string.Empty;
        public long ResponseTimeMs { get; set; }
    }

    public static class HttpService
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        public static async Task<HttpResponseData> SendRequestAsync(string method, string url, string? bodyContent = null, Dictionary<string, string>? headers = null)
        {
            var result = new HttpResponseData();
            var stopwatch = new Stopwatch();

            try
            {
                var httpMethod = new HttpMethod(method.ToUpper());
                var request = new HttpRequestMessage(httpMethod, url);

                if (headers != null)
                {
                    foreach (var header in headers)
                    {
                        request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                    }
                }

                if (httpMethod != HttpMethod.Get && !string.IsNullOrWhiteSpace(bodyContent))
                {
                    request.Content = new StringContent(bodyContent, Encoding.UTF8, "application/json");
                }

                stopwatch.Start();
                using (var response = await _httpClient.SendAsync(request))
                {
                    stopwatch.Stop();

                    result.ResponseTimeMs = stopwatch.ElapsedMilliseconds;
                    result.StatusCode = (int)response.StatusCode;
                    result.StatusDescription = response.StatusCode.ToString();

                    var bytes = await response.Content.ReadAsByteArrayAsync();
                    result.Body = Encoding.UTF8.GetString(bytes);
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                result.ResponseTimeMs = stopwatch.ElapsedMilliseconds;
                result.StatusCode = 500;
                result.StatusDescription = "Internal Error";
                result.Body = $"Помилка: {ex.Message}";
            }

            return result;
        }
    }
}