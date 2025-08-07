namespace FirstAlly.TransactionManager.Web.Services;
using System.Security.Claims;
using FirstAlly.TransactionManager.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;


public class CurrentUser(IHttpContextAccessor httpContextAccessor) : IUser
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public string? Id => this._httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
}
