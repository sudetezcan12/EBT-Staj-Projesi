using Application.Abstuct;
using Application.Abstuct.Servises;
using Domain.Entitiys;
using Infrastructure.Persistence.Servises;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using API.Security;

namespace API.Controllers
{
    public class LoginRequestModel
    {
        public string kullaniciAdi { get; set; }
        public int sifre { get; set; }
    }

    public class RegisterRequestModel
    {
        public string firmaAdi { get; set; } = string.Empty;
        public string kullaniciAdi { get; set; } = string.Empty;
        public int sifre { get; set; }
        public string rol { get; set; } = "Tasitan";
    }

    public class RoleUpdateRequestModel
    {
        public int userId { get; set; }
        public string rol { get; set; } = string.Empty;
    }

    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserControllers : AuthenticatedController
    {
        private readonly IUserServis _user;
        private readonly IUserRepository _users;
        private readonly SessionStore _sessions;

        public UserControllers(IUserServis user, IUserRepository users, SessionStore sessions)
        {
            _user = user;
            _users = users;
            _sessions = sessions;
        }



        [HttpPost]

        public IActionResult Login([FromBody] LoginRequestModel model)
        {
            // Servise modelin içinden çıkan değerleri yolluyoruz
            var user = _user.Login(model.kullaniciAdi, model.sifre);

            if (user == null)
            {
                return NotFound("Kullanıcı adı veya şifre hatalı!");
            }

            return Ok(new
            {
                user.Id,
                user.firma_adi,
                user.kullanici_adi,
                user.rol,
                token = _sessions.Create(user.Id)
            });
        }

        [HttpPost]
        public IActionResult Register([FromBody] RegisterRequestModel model)
        {
            if (string.IsNullOrWhiteSpace(model.firmaAdi) || string.IsNullOrWhiteSpace(model.kullaniciAdi))
                return BadRequest("Firma adı ve kullanıcı adı zorunludur.");

            if (_users.Find(x => x.kullanici_adi == model.kullaniciAdi).Any())
                return Conflict("Bu kullanıcı adı zaten kullanılıyor.");

            var user = new Users
            {
                firma_adi = model.firmaAdi.Trim(),
                kullanici_adi = model.kullaniciAdi.Trim(),
                sifre = model.sifre,
                rol = "Tasitan"
            };

            _users.create(user);
            return CreatedAtAction(nameof(Login), new { user.Id }, new
            {
                user.Id,
                user.firma_adi,
                user.kullanici_adi,
                user.rol
            });
        }

        [HttpGet]
        public IActionResult List()
        {
            if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
            if (!IsCarrier(activeUser!)) return Forbid();

            return Ok(_users.getall().Select(user => new
            {
                user.Id,
                user.firma_adi,
                user.kullanici_adi,
                user.rol
            }));
        }

        [HttpPut]
        public IActionResult UpdateRole([FromBody] RoleUpdateRequestModel model)
        {
            if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
            if (!IsCarrier(activeUser!) || !string.Equals(activeUser.rol, "Manager", StringComparison.OrdinalIgnoreCase))
                return Forbid();

            if (model.rol is not ("Tasitan" or "Tasiyan"))
                return BadRequest("Rol yalnızca Tasitan veya Tasiyan olabilir.");

            var targetUser = _users.Find(user => user.Id == model.userId).FirstOrDefault();
            if (targetUser is null) return NotFound("Kullanıcı bulunamadı.");
            if (string.Equals(targetUser.rol, "Manager", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Manager rolü değiştirilemez.");

            targetUser.rol = model.rol;
            _users.update(targetUser);
            return Ok(new { targetUser.Id, targetUser.kullanici_adi, targetUser.rol });
        }

    }
}
