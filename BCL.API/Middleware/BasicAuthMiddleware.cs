public class BasicAuthMiddleware
{
    private readonly RequestDelegate _next;
    private const string Username = "staff";
    private const string Password = "BCLyon2024";

    public BasicAuthMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader)
            || !authHeader.ToString().StartsWith("Basic "))
        {
            context.Response.StatusCode = 401;
            context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"BCL API\"";
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        var encoded = authHeader.ToString().Substring("Basic ".Length).Trim();
        var decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
        var parts = decoded.Split(':', 2);

        if (parts.Length != 2 || parts[0] != Username || parts[1] != Password)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid credentials");
            return;
        }

        await _next(context);
    }
}
