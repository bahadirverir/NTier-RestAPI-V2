using Entities.ErrorModel;
using Microsoft.AspNetCore.Identity;

namespace Presentation.Infrastructure;

public static class IdentityResultExtension
{
    public static ErrorDetails ToErrorDetails(this IdentityResult result)
    {
        var formattedErrors = result.Errors
            .Select(e => new
            {
                Field = ExtractFieldName(e.Code),
                Errors = new[] { e.Description }
            });

        return new ErrorDetails
        {
            StatusCode = 422,
            Message = formattedErrors
        };
    }

    private static string ExtractFieldName(string code)
    {
        // örnek Identity error codes:
        // "PasswordTooShort", "DuplicateUserName", "DuplicateEmail"
        
        if (code.Contains("Password", StringComparison.OrdinalIgnoreCase))
            return "Password";

        if (code.Contains("Email", StringComparison.OrdinalIgnoreCase))
            return "Email";

        if (code.Contains("UserName", StringComparison.OrdinalIgnoreCase))
            return "UserName";

        return "General";
    }
}
