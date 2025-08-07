namespace FirstAlly.TransactionManager.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

using FirstAlly.TransactionManager.Application.Common.Models;

public static class IdentityResultExtensions
{
    public static Result ToApplicationResult(this IdentityResult result) => result.Succeeded
            ? Result.Success()
            : Result.Failure(result.Errors.Select(e => e.Description));
}
