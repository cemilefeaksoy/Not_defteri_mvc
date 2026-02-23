using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using notdefteri.Models;

namespace notdefteri.Controllers;

public class NotlarController : Controller
{
    private readonly ILogger<NotlarController> _logger;

    public NotlarController(ILogger<NotlarController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        if (!VeriTabani.Notlars.Any())
        {
            VeriTabani.Notlars.AddRange(new List<Notlar>
            {
                new Notlar { Id = 1, Baslik = "Alışveriş", Icerik = "Süt al, peynir al", Tarih = DateTime.Now },
                new Notlar { Id = 2, Baslik = "Sipariş listesi", Icerik = "Amazon'dan ürün al", Tarih = DateTime.Now.AddDays(-1) },
                new Notlar { Id = 3, Baslik = "Yemek tarifleri", Icerik = "Kuru fasulye tarifi", Tarih = DateTime.Now.AddDays(-2) },
                new Notlar { Id = 4, Baslik = "Ödevler", Icerik = "Flutter ödev", Tarih = DateTime.Now.AddDays(-3) },
                new Notlar { Id = 5, Baslik = "Yapılacaklar", Icerik = "Evi temizle", Tarih = DateTime.Now.AddDays(-4) }
            });
        }

        return View(VeriTabani.Notlars);
    }


    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(Notlar not)
    {
        if (!ModelState.IsValid)
            return View(not);

        not.Id = VeriTabani.Notlars.Count > 0
            ? VeriTabani.Notlars.Max(n => n.Id) + 1
            : 1;

        not.Tarih = DateTime.Now;

        VeriTabani.Notlars.Add(not);

        return RedirectToAction("Index");
    }


    public IActionResult Sil(int id)
    {
        var not = VeriTabani.Notlars.FirstOrDefault(n => n.Id == id);

        if (not == null)
            return NotFound();

        VeriTabani.Notlars.Remove(not);

        return RedirectToAction("Index");
    }


    [HttpGet]
    public IActionResult Duzenle(int id)
    {
        var not = VeriTabani.Notlars.FirstOrDefault(n => n.Id == id);

        if (not == null)
            return NotFound();

        return View(not);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(Notlar not)
    {
        if (!ModelState.IsValid)
            return View(not);

        var eskiNot = VeriTabani.Notlars.FirstOrDefault(n => n.Id == not.Id);

        if (eskiNot == null)
            return NotFound();

        eskiNot.Baslik = not.Baslik;
        eskiNot.Icerik = not.Icerik;

        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}