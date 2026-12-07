using System.Net.Http.Headers;

namespace TechMove.GLMS.Web.Services.Api
{
// forwards the jwt (kept in the user's session) to the api on every outbound httpclient call
    public class ApiTokenHandler : DelegatingHandler
    {
        public const string TokenSessionKey = "GLMS_JWT";

        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApiTokenHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString(TokenSessionKey);
            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
