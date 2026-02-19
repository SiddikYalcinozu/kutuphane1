using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using kutuphane1.Models;

namespace kutuphane1.Controllers;

public class OgrenciController : Controller
{
    private readonly ILogger<OgrenciController> _logger;

    public OgrenciController(ILogger<OgrenciController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {

        if (Veritabani2.Ogrenciler.Count == 0)
        {
            List<Ogenci> ogrenciler = new List<Ogenci>
            {
                new Ogenci { Id = 1, Ad = "Ahmet", Soyad = "Yılmaz", Sinif = "10-A", OkulNo = "12345" },
                new Ogenci { Id = 2, Ad = "Ayşe", Soyad = "Demir", Sinif = "11-B", OkulNo = "67890" },
                new Ogenci { Id = 3, Ad = "Mehmet", Soyad = "Kara", Sinif = "12-C", OkulNo = "54321" },
                new Ogenci { Id = 4, Ad = "Elif", Soyad = "Çelik", Sinif = "10-A", OkulNo = "98765" },
                new Ogenci { Id = 5, Ad = "Can", Soyad = "Öztürk", Sinif = "11-B", OkulNo = "24680" },
                new Ogenci { Id = 6, Ad = "Zeynep", Soyad = "Aydın", Sinif = "12-C", OkulNo = "13579" },

            };
            Veritabani2.Ogrenciler.AddRange(ogrenciler);
        }
        return View(Veritabani2.Ogrenciler);
    }



    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Ekle(Ogenci ogrenci)
    {
        Veritabani2.Ogrenciler.Add(ogrenci);
        return RedirectToAction("Index");
    }

    public IActionResult Sil(int id)
    {
        var ogrenci = Veritabani2.Ogrenciler.FirstOrDefault(o => o.Id == id);
        if (ogrenci != null)
        {
            Veritabani2.Ogrenciler.Remove(ogrenci);
        }
        return RedirectToAction("Index");
    }

    



    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
