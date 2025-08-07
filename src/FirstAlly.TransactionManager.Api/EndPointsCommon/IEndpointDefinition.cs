namespace FirstAlly.TransactionManager.Web.Endpoints;

public interface IEndpointDefinition
{
    void DefineServices(IServiceCollection services);
    void DefineEndPoints(WebApplication app);
}
