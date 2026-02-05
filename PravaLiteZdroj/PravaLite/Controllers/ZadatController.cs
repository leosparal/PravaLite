using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PravaLite.Infrastructure;
using PravaLite.Infrastructure.Repository;
using System.Data;

namespace PravaLite.Controllers;

[ApiController]
[Route("data/zadat/")]
public class ZadatController : ControllerBase
{
    public readonly LoggedUser _currentUser;
    private readonly ZadatRepository _zadatRepository;

    private const string pageName = "zazadat-o-prava";

    public ZadatController(
        LoggedUser currentUser,
        ZadatRepository zadatRepository)
    {
        _currentUser = currentUser;
        _zadatRepository = zadatRepository;
    }

    [HttpGet("vzory")]
    public ActionResult<string> Vzory()
    {
        var view = _zadatRepository.Vzory(_currentUser.Login, pageName);

        string[] PozadovanePolozky = { "VzorNazev", "Popis", "idVzor" };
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

    [HttpGet("prava-vzoru")]
    public ActionResult<string> PravaVzoru()
    {
        int idVzor = Convert.ToInt32(HttpContext.Request.Query["vzor"]);

        var view = _zadatRepository.PravaVzoru(_currentUser.Login, pageName, idVzor);

        string[] PozadovanePolozky = { "NazevAplikace", "NazevSkupinaPrav", "PopisAplikace", "PopisSkupinaPrav", "PravoSchvaluje", "idSkupinaPrav" };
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

    [HttpPost("rekapitulace-zadosti")]
    [ValidateAntiForgeryToken]
    public ActionResult<RekapitulaceZadostiResponseDto> RekapitulaceZadosti()
    {
        string[] osoby = Convert.ToString(HttpContext.Request.Form["o"]).Split(';');
        string[] skupiny = Convert.ToString(HttpContext.Request.Form["p"]).Split(';');

        var result = _zadatRepository.RekapitulaceZadosti(_currentUser.Login, pageName, osoby, skupiny);

        return new RekapitulaceZadostiResponseDto(result.akce, result.results);
    }

    [HttpGet("rekapitulace-zadosti-shrnuti")]
    public ActionResult<string> RekapitulaceZadostiShrnuti()
    {
        int idAkce = Convert.ToInt32(HttpContext.Request.Query["a"]);

        var view = _zadatRepository.RekapitulaceZadostiShrnuti(idAkce);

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

    public record RekapitulaceZadostiResponseDto(int Akce, List<OperationResult> Results);
}