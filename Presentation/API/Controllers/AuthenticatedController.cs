using API.Security;
using Application.Abstuct;
using Domain.Entitiys;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public abstract class AuthenticatedController : ControllerBase
{
    protected bool TryGetUser(IUserRepository users, SessionStore sessions, out Users? user, out IActionResult? error)
    {
        var userId = sessions.GetUserId(Request.Headers.Authorization);
        user = userId.HasValue ? users.Find(item => item.Id == userId.Value).FirstOrDefault() : null;
        error = user is null ? Unauthorized("Oturum geçersiz veya süresi dolmuş.") : null;
        return user is not null;
    }

    protected static bool IsCarrier(Users user) =>
        string.Equals(user.rol, "Manager", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(user.rol, "Tasiyan", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(user.rol, "Taşıyan", StringComparison.OrdinalIgnoreCase);
}
