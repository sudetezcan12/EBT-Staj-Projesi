using Application.Abstuct.Servises;
using Domain.Entitiys;
using Microsoft.AspNetCore.Mvc;
using System;
using Application.Abstuct;
using API.Security;

namespace API.Controllers
{
    public class KapasiteBasvuruRequest
    {
        public int? noktaId { get; set; }
        public string? yeniNoktaAdi { get; set; }
        public int? makKapasite { get; set; }
        public int girilenKapasite { get; set; }
        public int baslangicTarihi { get; set; }
        public int bitisTarihi { get; set; }
    }

    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BasvurularController : AuthenticatedController
    {
        private readonly IBasvurularServis _servis;
        private readonly IUserRepository _users;
        private readonly SessionStore _sessions;
        private readonly INoktalarServis _noktalar;

        public BasvurularController(IBasvurularServis servis, IUserRepository users, SessionStore sessions, INoktalarServis noktalar)
        {
            _servis = servis;
            _users = users;
            _sessions = sessions;
            _noktalar = noktalar;
        }

        [HttpPost]
        public IActionResult Create([FromBody] basvurular basvuru)
        {
            try
            {
                if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
                if (IsCarrier(activeUser!)) return Forbid();
                basvuru.firmaId = activeUser!.Id;
                _servis.KapasiteBasvurusuYap(basvuru);
                return Ok(new { Mesaj = "Kapasite başvurusu başarıyla alındı.", basvuru.Id });
            }
            catch (Exception ex)
            {
               
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateWithPoint([FromBody] KapasiteBasvuruRequest request)
        {
            try
            {
                if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
                if (IsCarrier(activeUser!)) return Forbid();

                var noktaId = request.noktaId;
                if (!noktaId.HasValue && !string.IsNullOrWhiteSpace(request.yeniNoktaAdi))
                {
                    if (!request.makKapasite.HasValue || request.makKapasite <= 0)
                        return BadRequest("Yeni nokta için MAK değeri zorunludur.");

                    var yeniNokta = new Noktalar
                    {
                        nokta_adi = request.yeniNoktaAdi.Trim(),
                        mak_kapasite = request.makKapasite.Value,
                        firma_id = activeUser!.Id
                    };
                    _noktalar.NoktaEkle(yeniNokta);
                    noktaId = yeniNokta.Id;
                }

                if (!noktaId.HasValue) return BadRequest("Kayıtlı bir nokta seçin veya yeni nokta tanımlayın.");

                var basvuru = new basvurular
                {
                    nokta_id = noktaId.Value,
                    firmaId = activeUser!.Id,
                    girilen_kapasite = request.girilenKapasite,
                    baslangic_tarihi = request.baslangicTarihi,
                    bitis_tarihi = request.bitisTarihi
                };
                _servis.KapasiteBasvurusuYap(basvuru);
                return Ok(new { Mesaj = "Başvuru alındı ve taşıyan onayına gönderildi.", basvuru.Id, basvuru.nokta_id });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult List(int? firmaId)
        {
            if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
            return Ok(_servis.BasvurulariGetir(IsCarrier(activeUser!) ? firmaId : activeUser!.Id));
        }

        [HttpPut]
        public IActionResult Approve(int id)
        {
            try
            {
                if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
                if (!IsCarrier(activeUser!)) return Forbid();
                _servis.BasvuruOnayla(id);
                return Ok("Kapasite başvurusu onaylandı.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
