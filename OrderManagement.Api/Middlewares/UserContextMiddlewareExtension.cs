namespace OrderManagement.Api.Middlewares
{
    public static class UserContextMiddlewareExtension
    {
        public static IApplicationBuilder UseUserContext(this IApplicationBuilder app)
        {
            return app.UseMiddleware<UserContextMiddleware>();
        }
    }
}
