using Application.Abstuct;
using Application.Abstuct.Servises;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application.Abstuct;
using API.Security;

namespace API.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]

    public class TahsisatController : AuthenticatedController
    {
        //private readonly ITahsisatRepository _tahsisat;
        private readonly ITahsisatServis _servis;
        private readonly IUserRepository _users;
        private readonly SessionStore _sessions;

        public TahsisatController(ITahsisatServis servis, IUserRepository users, SessionStore sessions)
        {
            //_tahsisat = tahsisat;
            _servis = servis;
            _users = users;
            _sessions = sessions;
        }

        [HttpPost]
        public IActionResult Create(int Id)
        {
            try
            {
                if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
                if (!IsCarrier(activeUser!)) return Forbid();
                var hesaplananTutar = _servis.TahsisatHesaplama(Id);

                return Ok(new { Mesaj = "Tahsisat başarıyla hesaplandı ve veritabanına kaydedildi.", Tutar = hesaplananTutar });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }



    }
}
