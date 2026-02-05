using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PravaLite.Infrastructure;
using PravaLite.Infrastructure.Repository;
using System.Data;

namespace PravaLite.Controllers;

[ApiController]
[Route("data/delegace/")]
public class DelegaceController : ControllerBase
{
    public readonly LoggedUser _currentUser;
    private readonly DelegaceRepository _delegaceRepository;
    IMemoryCache _memoryCache;

    private const string pageName = "delegace-prav";

    public DelegaceController(
        LoggedUser currentUser,
        DelegaceRepository delegaceRepository,
        IMemoryCache memoryCache)
    {
        _currentUser = currentUser;
        _delegaceRepository = delegaceRepository;
        _memoryCache = memoryCache;
    }

    [HttpGet("delegovat-osoby")]
    public ActionResult<string> DelegovatOsoby()
    {
        var view = new DataView();
        var cacheKey = "PL_DataDelegovatOsoby_" + _currentUser.Id;

        if (!_memoryCache.TryGetValue(cacheKey, out view))
        {
            view = _delegaceRepository.PodrizeneOsoby(_currentUser.Login, pageName);
            _memoryCache.Set(cacheKey, view, DateTime.Now.AddMinutes(5));
        }
        view.RowFilter = string.Empty;

        int pocetZaznamu = view.Count;

        string[] PozadovanePolozky = { "Firma", "OSCIS", "JMENO", "PRIJMENI", "funkce", "Oddeleni", "IDOsoba" };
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

    [HttpGet("delegovane-osoby")]
    public ActionResult<string> DelegovaneOsoby()
    {
        var view = _delegaceRepository.PredanePravomoce(_currentUser.Login, pageName);

        string[] PozadovanePolozky = { "PredanoOSCIS", "PredanoJmeno", "dtZastup_od", "dtZastup_do", "prPredatGarance_cvtxt", "prPredatRozpPoz_cvtxt", "Ucastnitse_cvtxt", "PredanoOddeleni", "PredanoFunkce", "idOsoba" };
        string json = "{ \"data\": [";
        int y = 0;
        foreach (DataRowView Udaj in view)
        {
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
            //if (y > 50) { break; }
        }
        if (view.Count > 0)
        {
            json = json.Substring(0, json.Length - 1);
        }
        json += "]}";

        return json;
    }

    [HttpPost("delegovat-prava")]
    [ValidateAntiForgeryToken]
    public List<OperationResult> DelegovatPrava()
    {
        try
        {
            int idOsoba = Convert.ToInt32(HttpContext.Request.Form["o"]);
            string dtod = SharedFunctions.StripHTML(Convert.ToString(HttpContext.Request.Form["dtod"]));
            string dtdo = SharedFunctions.StripHTML(Convert.ToString(HttpContext.Request.Form["dtdo"]));
            int vlGarance = Convert.ToInt32(HttpContext.Request.Form["garance"]);
            int vlRozpracovane = Convert.ToInt32(HttpContext.Request.Form["rozpracovane"]);
            int vlSchvalovani = Convert.ToInt32(HttpContext.Request.Form["schvalovani"]);

            return _delegaceRepository.PredejPravomoce(_currentUser.Login, pageName, idOsoba, vlGarance, vlRozpracovane, vlSchvalovani, dtod, dtdo);
        }
        catch (Exception ex)
        {
            return [new OperationResult(false, ex.Message)];
        }
    }

    [HttpPost("zrusit-delegaci")]
    [ValidateAntiForgeryToken]
    public List<OperationResult> ZrusitDelegaci()
    {
        try
        {

            return _delegaceRepository.VratPravomoce(_currentUser.Login, pageName);
        }
        catch (Exception ex)
        {
            return [new OperationResult(false, ex.Message)];
        }
    }
}
