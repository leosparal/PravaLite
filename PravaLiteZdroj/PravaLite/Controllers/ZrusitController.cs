using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PravaLite.Infrastructure;
using PravaLite.Infrastructure.Repository;
using System.Data;

namespace PravaLite.Controllers;

[ApiController]
[Route("data/zrusit/")]
public class ZrusitController : ControllerBase
{
    public readonly LoggedUser _currentUser;
    private readonly ZrusitRepository _zrusitRepository;

    private const string pageName = "zrusit-prava";

    public ZrusitController(
        LoggedUser currentUser,
        ZrusitRepository zrusitRepository)
    {
        _currentUser = currentUser;
        _zrusitRepository = zrusitRepository;
    }

    [HttpGet("rekapitulace-zruseni")]
    public ActionResult<string> DelegovaneOsoby()
    {
        string[] osoby = Convert.ToString(HttpContext.Request.Query["o"]).Split(';');
        string[] skupiny = Convert.ToString(HttpContext.Request.Query["p"]).Split(';');

        var view = _zrusitRepository.RekapitulaceZruseni(_currentUser.Login, pageName, osoby, skupiny);

        string[] PozadovanePolozky = { "OSCIS", "JMENO", "PRIJMENI", "FirmaAplikace", "NazevAplikace", "NazevSkupinaPrav", "PopisAplikace", "PopisSkupinaPrav", "Priority", "Hlaseni", "idAkce", "idAkcePozadavekPravaDet" };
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

    [HttpGet("hromadne-zruseni-prav")]
    public ActionResult<string> HromadneZruseniPrav()
    {
        var view = _zrusitRepository.PozadavkyKeZruseni(_currentUser.Login, pageName);

        string[] PozadovanePolozky = { "Firma", "OSCIS", "JMENO", "PRIJMENI", "funkce", "Oddeleni", "KonecPracPomeru", "IDPozadavekPrava" };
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

    [HttpPost("zruseni-prav-osoby")]
    [ValidateAntiForgeryToken]
    public List<OperationResult> ZruseniPravOsoby()
    {
        try
        {
            int idPozadavekPrava = Convert.ToInt32(HttpContext.Request.Form["prava"]);

            return _zrusitRepository.OdesliPozadavekNaZruseni(_currentUser.Login, pageName, idPozadavekPrava);
        }
        catch (Exception ex)
        {
            return [new OperationResult(false, ex.Message)];
        }
    }
}
