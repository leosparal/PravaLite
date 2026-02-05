using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PravaLite.Infrastructure;
using PravaLite.Infrastructure.Repository;
using System.Data;

namespace PravaLite.Controllers;

[ApiController]
[Route("data/common/")]
public class CommonController : ControllerBase
{
    public readonly LoggedUser _currentUser;
    private readonly CommonRepository _commonRepository;
    IMemoryCache _memoryCache;

    private string pageName = "common";

    public CommonController(
        LoggedUser currentUser,
        CommonRepository commonRepository,
            IMemoryCache memoryCache)
    {
        _currentUser = currentUser;
        _commonRepository = commonRepository;
        _memoryCache = memoryCache;
    }

    [HttpPost("upresneni-pozadavku")]
    [ValidateAntiForgeryToken]
    public List<OperationResult> UpresneniPozadavku()
    {
        try
        {
            int idDetail = Convert.ToInt32(HttpContext.Request.Form["detail"]);
            string text = SharedFunctions.StripHTML(Convert.ToString(HttpContext.Request.Form["text"]));

            return _commonRepository.UpresneniPozadavku(idDetail, text);
        }
        catch (Exception ex)
        {
            return [new OperationResult(false, ex.Message)];
        }
    }

    [HttpPost("potvrzeni-zadosti")]
    [ValidateAntiForgeryToken]
    public List<OperationResult> PotvrzeniZadosti()
    {
        try
        {
            int idAkce = Convert.ToInt32(HttpContext.Request.Form["akce"]);
            var text = Convert.ToString(HttpContext.Request.Form["text"]) ?? string.Empty;

            return _commonRepository.ZpracujAkci(_currentUser.Login, pageName, idAkce, SharedFunctions.StripHTML(text));
        }
        catch (Exception ex)
        {
            return [new OperationResult(false, ex.Message)];
        }
    }

    [HttpGet("podrizene-osoby")]
    public ActionResult<string> DelegovatOsoby()
    {
        var view = new DataView();
        var cacheKey = "PL_DataPodrizeneOsoby_" + _currentUser.Id;

        if (!_memoryCache.TryGetValue(cacheKey, out view))
        {
            view = _commonRepository.PodrizeneOsoby(_currentUser.Login, pageName);
            _memoryCache.Set(cacheKey, view, DateTime.Now.AddMinutes(10));
        }
        view.RowFilter = string.Empty;

        int pocetZaznamu = view.Count;

        string[] PozadovanePolozky = { "Firma", "OSCIS", "JMENO", "PRIJMENI", "funkce", "Oddeleni", "JmenoNadrizeny", "ADLogin", "IDOsoba" };
        string[] FiltrovanePolozky = { "OSCIS", "JMENO", "PRIJMENI" };

        // Řazení
        string paramRazeniSloupec = Convert.ToString(HttpContext.Request.Query["order[0][column]"]);
        string paramRazeniSmer = Convert.ToString(HttpContext.Request.Query["order[0][dir]"]);
        if (!string.IsNullOrEmpty(paramRazeniSloupec) && !string.IsNullOrEmpty(paramRazeniSmer))
        {
            view.Sort = Convert.ToString(HttpContext.Request.Query["columns[" + paramRazeniSloupec + "][data]"]) + ' ' + paramRazeniSmer;
        }

        // Filtr
        string paramFiltr = Convert.ToString(HttpContext.Request.Query["search[value]"]);
        if (!string.IsNullOrEmpty(paramFiltr))
        {
            string filtr = string.Empty;
            for (int i = 0; i < FiltrovanePolozky.Length; i++)
            {
                filtr += "CONVERT(" + FiltrovanePolozky[i] + ", System.String) like '%" + paramFiltr + "%'";
                if (i != FiltrovanePolozky.Length - 1)
                {
                    filtr += " OR ";
                }
            }
            view.RowFilter = filtr;
        }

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

    [HttpGet("aktivni-prava")]
    public ActionResult<string> AktivniPrava()
    {
        var view = _commonRepository.AktivniSkupinaPrav(_currentUser.Login, pageName);
        view.RowFilter = string.Empty;

        int pocetZaznamu = view.Count;

        string[] PozadovanePolozky = { "NazevAplikace", "NazevSkupinaPrav", "PopisAplikace", "PopisSkupinaPrav", "Firma", "PravoSchvaluje", "idSkupinaPrav" };
        string[] FiltrovanePolozky = { "NazevAplikace", "NazevSkupinaPrav" };

        // Řazení
        string paramRazeniSloupec = Convert.ToString(HttpContext.Request.Query["order[0][column]"]);
        string paramRazeniSmer = Convert.ToString(HttpContext.Request.Query["order[0][dir]"]);
        if (!string.IsNullOrEmpty(paramRazeniSloupec) && !string.IsNullOrEmpty(paramRazeniSmer))
        {
            view.Sort = Convert.ToString(HttpContext.Request.Query["columns[" + paramRazeniSloupec + "][data]"]) + ' ' + paramRazeniSmer;
        }

        // Filtr
        string paramFiltr = Convert.ToString(HttpContext.Request.Query["search[value]"]);
        if (!string.IsNullOrEmpty(paramFiltr))
        {
            string filtr = string.Empty;
            for (int i = 0; i < FiltrovanePolozky.Length; i++)
            {
                filtr += "CONVERT(" + FiltrovanePolozky[i] + ", System.String) like '%" + paramFiltr + "%'";
                if (i != FiltrovanePolozky.Length - 1)
                {
                    filtr += " OR ";
                }
            }
            view.RowFilter = filtr;
        }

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
}