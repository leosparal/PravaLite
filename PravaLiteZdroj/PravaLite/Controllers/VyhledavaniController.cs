using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PravaLite.Infrastructure;
using PravaLite.Infrastructure.Repository;
using System.Data;

namespace PravaLite.Controllers;

[ApiController]
[Route("data/vyhledavani/")]
public class VyhledavaniController : ControllerBase
{
    public readonly LoggedUser _currentUser;
    private readonly VyhledavaniRepository _vyhledavaniRepository;
    IMemoryCache _memoryCache;

    private const string pageName = "vyhledavani";

    public VyhledavaniController(
        LoggedUser currentUser,
        VyhledavaniRepository vyhledavaniRepository,
        IMemoryCache memoryCache)
    {
        _currentUser = currentUser;
        _vyhledavaniRepository = vyhledavaniRepository;
        _memoryCache = memoryCache;
    }

    [HttpGet("moje-pozadavky")]
    public ActionResult<string> MojePozadavky()
    {
        var view = _vyhledavaniRepository.MojePozadavky(_currentUser.Login, pageName);
        view.RowFilter = string.Empty;

        int pocetZaznamu = view.Count;

        string[] PozadovanePolozky = { "CisloPozadavku", "vlStavPozadavekPravaTXT", "OsobniCislo", "Jmeno", "Prijmeni", "OsobaFirma", "NazevAplikace", "PopisAplikace", "AplikaceFirma", "AplikaceBarva", "NazevSkupinaPrav", "PopisSkupinaPrav", "PoznamkaDetail", "vlStavPozadavekPravaDetTXT", "dtPozadavek", "Schvalovatele", "CisloPozadavku" };
        string[] FiltrovanePolozky = { "CisloPozadavku", "OsobniCislo", "Jmeno", "Prijmeni", "NazevAplikace", "NazevSkupinaPrav", "vlStavPozadavekPravaDetTXT" };

        // Řazení
        string paramRazeniSloupec = Convert.ToString(HttpContext.Request.Query["order[0][column]"]);
        string paramRazeniSmer = Convert.ToString(HttpContext.Request.Query["order[0][dir]"]);
        if (!string.IsNullOrEmpty(paramRazeniSloupec) && !string.IsNullOrEmpty(paramRazeniSmer))
        {
            view.Sort = Convert.ToString(HttpContext.Request.Query["columns[" + paramRazeniSloupec + "][data]"]) + ' ' + paramRazeniSmer;
        }

        // Filtr
        string filtr = string.Empty;

        string paramFiltr = Convert.ToString(HttpContext.Request.Query["search[value]"]);
        if (!string.IsNullOrEmpty(paramFiltr))
        {
            filtr += "(";
            for (int i = 0; i < FiltrovanePolozky.Length; i++)
            {
                filtr += "CONVERT(" + FiltrovanePolozky[i] + ", System.String) like '%" + paramFiltr + "%'";
                if (i != FiltrovanePolozky.Length - 1)
                {
                    filtr += " OR ";
                }
            }
            filtr += ")";
        }

        // Daum
        string dataDatum = Convert.ToString(HttpContext.Request.Query["dt"]);
        if (!string.IsNullOrEmpty(dataDatum))
        {
            if (!string.IsNullOrEmpty(filtr)) { filtr += " AND "; }
            filtr += "dtPozadavek = '" + DateTime.Parse(dataDatum).ToString("yyyy-MM-dd 00:00:00") + "'";
        }

        // Stav
        string dataStav = Convert.ToString(HttpContext.Request.Query["stav"]);
        if (!string.IsNullOrEmpty(dataStav) && dataStav != "00000")
        {
            if (!string.IsNullOrEmpty(filtr)) { filtr += " AND "; }
            filtr += "vlStavPozadavekPravaDet in (";
            filtr += (dataStav.Substring(0, 1) == "1") ? "'1'," : ""; // Čeká na schválení
            filtr += (dataStav.Substring(1, 1) == "1") ? "'2'," : ""; // Čeká na realizaci
            filtr += (dataStav.Substring(2, 1) == "1") ? "'0'," : ""; // Připraveno
            filtr += (dataStav.Substring(3, 1) == "1") ? "'3'," : ""; // Realizováno
            filtr += (dataStav.Substring(4, 1) == "1") ? "'-1'," : ""; // Zamítnuto
            filtr = filtr.Substring(0, filtr.Length - 1) + ")";
        }

        view.RowFilter = filtr;


        // Stránkování
        int paramStart = Convert.ToInt32(HttpContext.Request.Query["start"]);
        int paramLength = Convert.ToInt32(HttpContext.Request.Query["length"]);
        if (paramLength <= 0) { paramLength = pocetZaznamu; }

        string json = "{\"recordsTotal\": " + Convert.ToString(pocetZaznamu) + ", \"recordsFiltered\": " + Convert.ToString(view.Count) + ", \"data\": [";
        int y = 0;
        foreach (DataRowView Udaj in view)
        {
            if (y < paramStart) { y++; continue; } // Stránkování - položky předchozích stran
            json += "{";
            for (int i = 0; i < PozadovanePolozky.Length; i++)
            {
                string identifikator = PozadovanePolozky[i];
                if (i == PozadovanePolozky.Length - 1) { identifikator = "DT_RowId"; }
                string PozadovanaPolozka = PozadovanePolozky[i];
                json += "\"" + identifikator + "\":\"" + Convert.ToString(Udaj[PozadovanaPolozka]).Replace("\"", "'").Replace("\t", "").Replace("\n", "").Replace("\r", "").Replace("\\", "\\\\") + "\",";
            }
            json = json.Substring(0, json.Length - 1);
            json += "},";
            y++;
            if (y >= paramStart + paramLength) { break; } // Stránkování - položky dalších stran
        }
        if (view.Count > 0)
        {
            json = json.Substring(0, json.Length - 1);
        }
        json += "]}";

        return json;
    }

    [HttpGet("prava-osoby")]
    public ActionResult<string> PravaOsoby()
    {
        int idOsoba = Convert.ToInt32(HttpContext.Request.Query["osoba"]);

        var view = _vyhledavaniRepository.PravaOsoby(_currentUser.Login, pageName, idOsoba);

        string[] PozadovanePolozky = { "Firma", "NazevAplikace", "NazevSkupinaPrav", "PopisAplikace", "idSkupinaPrav", "dtPlatnostPravaDo", "PopisSkupinaPrav", "PravoSchvaluje", "IDPRAVA" };
        string json = "{ \"data\": [";
        int y = 0;
        foreach (DataRowView Udaj in view)
        {
            json += "{";
            for (int i = 0; i < PozadovanePolozky.Length; i++)
            {
                string identifikator = PozadovanePolozky[i]; // i.ToString();
                if (i == PozadovanePolozky.Length - 1) { identifikator = "DT_RowId"; }
                string PozadovanaPolozka = PozadovanePolozky[i];
                json += "\"" + identifikator + "\":\"" + Convert.ToString(Udaj[PozadovanaPolozka]).Replace("\"", "'").Replace("\t", "").Replace("\n", "").Replace("\r", "").Replace("\\", "\\\\") + "\",";
            }
            json = json.Substring(0, json.Length - 1);
            json += "},";
            y++;
            //if (y > 50) { break; }
        }
        if (view.Count > 0)
        {
            json = json.Substring(0, json.Length - 1);
        }
        json += "]}";

        return json;
    }

    [HttpPost("hesla-osoby")]
    public ActionResult<string> HeslaOsoby()
    {
        int idOsoba = Convert.ToInt32(HttpContext.Request.Form["osoba"]);

        var view = _vyhledavaniRepository.HeslaOsoby(_currentUser.Login, pageName, idOsoba);

        string r = "<table class=\"dataTable\">";
        r += "<tr><th>Aplikace</th><th>Login</th><th>Heslo</th></tr>";

        foreach (DataRowView Udaj in view)
        {
            r += "<tr><td>" + Convert.ToString(Udaj["NazevAplikace"]) + "</td><td>" + Convert.ToString(Udaj["login"]) + "</td><td>" + Convert.ToString(Udaj["heslo"]) + "</td></tr>";
        }

        r += "</table>";

        return r;
    }
}