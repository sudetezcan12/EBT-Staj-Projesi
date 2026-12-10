using Application.Abstuct;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using API.Security;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class RaporlarController : AuthenticatedController
{
    private readonly ITahsisatRepository _tahsisatlar;
    private readonly IBasvurularRepository _basvurular;
    private readonly INoktalarRepository _noktalar;
    private readonly IUserRepository _users;
    private readonly SessionStore _sessions;

    public RaporlarController(ITahsisatRepository tahsisatlar, IBasvurularRepository basvurular, INoktalarRepository noktalar, IUserRepository users, SessionStore sessions)
    {
        _tahsisatlar = tahsisatlar;
        _basvurular = basvurular;
        _noktalar = noktalar;
        _users = users;
        _sessions = sessions;
    }

    private sealed record FaturaIcmalSatiri(int FirmaId, string FirmaAdi, decimal GunlukTutar, int ToplamTutar, int TahsisatSayisi);

    private List<FaturaIcmalSatiri> FaturaIcmaliniGetir()
    {
        var firmaAdlari = _users.getall().ToDictionary(user => user.Id, user => user.firma_adi);
        var ozet = _tahsisatlar.getall()
            .GroupBy(tahsisat => tahsisat.firmaid)
            .Select(group => new FaturaIcmalSatiri(
                group.Key,
                firmaAdlari.GetValueOrDefault(group.Key, "Bilinmeyen Firma"),
                group.Sum(tahsisat => tahsisat.miktar * 2.5m),
                group.Sum(tahsisat => tahsisat.HesaplananTutar),
                group.Count()))
            .OrderBy(x => x.FirmaAdi)
            .ToList();

        return ozet;
    }

    [HttpGet]
    public IActionResult FaturaIcmal()
    {
        if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
        if (!IsCarrier(activeUser!)) return Forbid();
        return Ok(FaturaIcmaliniGetir());
    }

    [HttpGet]
    public IActionResult FaturaIcmalCsv()
    {
        if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
        if (!IsCarrier(activeUser!)) return Forbid();
        var satirlar = FaturaIcmaliniGetir();
        var csv = new StringBuilder("Firma;Tahsisat Sayısı;Günlük Tutar;Toplam Tutar\n");

        foreach (var satir in satirlar)
            csv.AppendLine($"{satir.FirmaAdi};{satir.TahsisatSayisi};{satir.GunlukTutar};{satir.ToplamTutar}");

        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv; charset=utf-8", "fatura-icmal.csv");
    }

    [HttpGet]
    public IActionResult BenimFaturaIcmalim()
    {
        if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;
        return Ok(FaturaIcmaliniGetir().Where(satir => satir.FirmaId == activeUser!.Id));
    }

    private sealed record GunlukTahsilatSatiri(int FirmaId, int BasvuruId, string Nokta, int Tarih, int GunlukKapasite, decimal Katsayi, decimal Tutar, string Durum);

    [HttpGet]
    public IActionResult GunlukTahsilat()
    {
        if (!TryGetUser(_users, _sessions, out var activeUser, out var error)) return error!;

        // Saat 08:00'den itibaren bir önceki gün kesinleşmiş kabul edilir.
        var simdi = DateTime.Now;
        var kesinlesmeSiniri = simdi.TimeOfDay >= TimeSpan.FromHours(8)
            ? simdi.Date
            : simdi.Date.AddDays(-1);
        var noktalar = _noktalar.getall().ToDictionary(nokta => nokta.Id);
        var satirlar = new List<GunlukTahsilatSatiri>();

        foreach (var basvuru in _basvurular.getall())
        {
            if (!IsCarrier(activeUser!) && basvuru.firmaId != activeUser!.Id) continue;
            if (basvuru.onay_durumu != "ok") continue;
            if (!noktalar.TryGetValue(basvuru.nokta_id, out var nokta) || nokta.onay_durumu != "ok") continue;

            if (!DateTime.TryParseExact(basvuru.baslangic_tarihi.ToString(), "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out var baslangic) ||
                !DateTime.TryParseExact(basvuru.bitis_tarihi.ToString(), "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out var bitis)) continue;

            for (var tarih = baslangic.Date; tarih < bitis.Date; tarih = tarih.AddDays(1))
            {
                var tarihNo = int.Parse(tarih.ToString("yyyyMMdd"));
                satirlar.Add(new GunlukTahsilatSatiri(
                    basvuru.firmaId,
                    basvuru.Id,
                    nokta.nokta_adi,
                    tarihNo,
                    basvuru.girilen_kapasite,
                    2.5m,
                    basvuru.girilen_kapasite * 2.5m,
                    tarih < kesinlesmeSiniri ? "Kesinleşti" : "Tahmini"));
            }
        }

        return Ok(satirlar.OrderBy(satir => satir.Tarih).ThenBy(satir => satir.Nokta));
    }
}
