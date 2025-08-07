namespace FirstAlly.TransactionManager.Web.Endpoints;
public class ServiceDefinition : IEndpointDefinition
{
    public void DefineEndPoints(WebApplication app)
    {
        app.MapGroup("/api/auth")
                .AuthGroup()
                .RequireCors("corsapp")
                .RequireRateLimiting("LimitPolicy")
                .WithTags("Auth");

    }
    public void DefineServices(IServiceCollection services)
    {

    }
}
