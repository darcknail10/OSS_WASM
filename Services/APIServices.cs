using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HOSP_OSS_WASM.Services
{
    public class APIServices : IAPIServices
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseURL;

        public APIServices(HttpClient httpClient)
        {
            _httpClient = httpClient;

            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

        }
        public async Task<T> InvokeGetAsync<T>(string uri)
        {
            var options = new JsonSerializerOptions()
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                PropertyNameCaseInsensitive = true
            };
            return await _httpClient.GetFromJsonAsync<T>(GetURL(uri), options);
        }

        public async Task<T> InvokePostAsync<T>(string uri, T obj)
        {
            var response = await _httpClient.PostAsJsonAsync(GetURL(uri), obj);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<HttpResponseMessage> InvokePostWithDataAsync<T>(string uri, T obj)
        {

            var response = await _httpClient.PostAsJsonAsync(GetURL(uri), obj);
            response.EnsureSuccessStatusCode();
            return response;

            //var ret = await respMsg.Content.ReadFromJsonAsync<APIResponseContainer<IEnumerable<designtemplates>>>();

            //return ret;

        }
        public async Task<HttpResponseMessage> InvokePostWithDataAsyncList<T>(string uri, List<T> obj)
        {

            var response = await _httpClient.PostAsJsonAsync(GetURL(uri), obj);
            response.EnsureSuccessStatusCode();
            return response;

        }

        public async Task<T> InvokeRetPostAsync<T, U>(string uri, U obj)
        {
            var response = await _httpClient.PostAsJsonAsync(uri, obj);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task<HttpResponseMessage> InvokePutAsync<T>(string uri, T obj)
        {
            var response = await _httpClient.PutAsJsonAsync(GetURL(uri), obj);
            response.EnsureSuccessStatusCode();
            return response;
        }

        public async Task<T> InvokeRetPutAsync<T, U>(string uri, T obj)
        {
            var response = await _httpClient.PutAsJsonAsync(GetURL(uri), obj);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        public async Task InvokeDeleteAsync<T>(string uri)
        {
            var response = await _httpClient.DeleteAsync(GetURL(uri));
            response.EnsureSuccessStatusCode();
        }

        private string GetURL(string uri)
        {
            return $"{_baseURL}/{uri}";
        }
    }
}
