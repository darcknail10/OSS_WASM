namespace HOSP_OSS_WASM.Services
{
    public interface IAPIServices
    {
        Task InvokeDeleteAsync<T>(string uri);
        Task<T> InvokeGetAsync<T>(string uri);
        Task<T> InvokePostAsync<T>(string uri, T obj);
        Task<HttpResponseMessage> InvokePostWithDataAsync<T>(string uri, T obj);
        Task<HttpResponseMessage> InvokePostWithDataAsyncList<T>(string uri, List<T> obj);
        Task<HttpResponseMessage> InvokePutAsync<T>(string uri, T obj);
        Task<T> InvokeRetPostAsync<T, U>(string uri, U obj);
    }
}
