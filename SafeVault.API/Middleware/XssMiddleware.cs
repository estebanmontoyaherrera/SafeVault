using System.Text.Encodings.Web;

namespace SafeVault.API.Middleware
{
    public class XssMiddleware
    {
        private readonly RequestDelegate _next;

        public XssMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var encoder = HtmlEncoder.Default;

            foreach (var key in context.Request.Query.Keys)
            {
                var value = context.Request.Query[key].ToString();

                var sanitized = encoder.Encode(value);

                if (value != sanitized)
                {
                    context.Response.StatusCode = 400;
                    await context.Response.WriteAsync("Potential XSS attack detected.");
                    return;
                }
            }

            await _next(context);
        }
    }
}