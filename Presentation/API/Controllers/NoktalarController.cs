using Application.Abstuct.Servises;
using Domain.Entitiys;
using Domain.Entitiys;
using Microsoft.AspNetCore.Mvc;
using Application.Abstuct;
using API.Security;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class NoktalarController : AuthenticatedController
    {
        private readonly INoktalarServis _servis;
        private readonly IUserRepository _users;
        private readonly SessionStore _sessions;

        public NoktalarController(INoktalarServis servis, IUserRepository users, SessionStore sessions)
        {
            _servis = servis;
            _users = users;
            _sessions = sessions;
        }

        [HttpPost]
        public IActionResult Create([FromBody] Noktalar nokta)
        {
            if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
            if (IsCarrier(activeUser!)) return Forbid();
            nokta.firma_id = activeUser!.Id;
            _servis.NoktaEkle(nokta);
            return Ok("Nokta oluşturuldu, Taşıyıcı onayı bekleniyor.");
        }

        [HttpGet]
        public IActionResult List(int? firmaId)
        {
            if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
            return Ok(_servis.NoktalariGetir(IsCarrier(activeUser!) ? firmaId : activeUser!.Id));
        }

        [HttpPut]
        public IActionResult Approve(int id)
        {
            if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
            if (!IsCarrier(activeUser!)) return Forbid();
           
            _servis.NoktaOnayla(id);
            return Ok("Nokta başarıyla onaylandı.");
        }
    }
}
