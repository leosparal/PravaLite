using Microsoft.AspNetCore.Mvc;
using PravaLite.Infrastructure.Repository;
using PravaLite.Infrastructure;
using System.Data;

namespace PravaLite.Controllers;

[ApiController]
[Route("data/schvaleni-prav/")]
public class SchvaleniController : ControllerBase
{
    public readonly LoggedUser _currentUser;
    private readonly SchvaleniRepository _schvaleniRepository;

    private const string pageName = "schvaleni-prav";

    public SchvaleniController(
        LoggedUser currentUser,
        SchvaleniRepository schvaleniRepository)
    {
        _currentUser = currentUser;
        _schvaleniRepository = schvaleniRepository;
    }

    [HttpGet("schvaleni")]
    public ActionResult<string> DelegovaneOsoby()
    {
        var view = _schvaleniRepository.PozadavkyKeSchvaleni(_currentUser.Login, pageName);

        string[] PozadovanePolozky = { "OsobaFirma", "OsobniCislo", "Jmeno", "Prijmeni", "Funkce", "Oddeleni", "Nadrizeny", "NazevAplikace", "PopisAplikace", "NazevSkupinaPrav", "PopisSkupinaPrav", "PoznamkaPozadavek", "PoznamkaDetail", "RoleSchvalovatele", "idOsoba", "idAplikace", "idSkupinaPrav", "idPozadavekPrava", "idPozadavekPravaDet" };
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

    [HttpPost("rekapitulace-set")]
    [ValidateAntiForgeryToken]
    public ActionResult<RekapitulaceSetResponseDto> RekapitulaceSet()
    {
        try
        {
            var zaznamy = Convert.ToString(HttpContext.Request.Form["p"]).Split(';');
            var result = _schvaleniRepository.RekapitulaceSet(_currentUser.Login, pageName, zaznamy);
            return new RekapitulaceSetResponseDto(result.akce, result.results);
        }
        catch (Exception ex)
        {
            return new RekapitulaceSetResponseDto(0, [new OperationResult(false, ex.Message)]);
        }
    }

    [HttpPost("rekapitulace-get")]
    public ActionResult<string> RekapitulaceGet()
    {
        var idAkce = Convert.ToInt32(HttpContext.Request.Form["p"]);

        var view = _schvaleniRepository.RekapitulaceGet(_currentUser.Login, pageName, idAkce);

        string[] PozadovanePolozky = { "OSCIS", "JMENO", "PRIJMENI", "FirmaAplikace", "NazevAplikace", "NazevSkupinaPrav", "PopisAplikace", "PopisSkupinaPrav", "Priority", "prZrusPrava", "Hlaseni", "idAkce", "idAkcePozadavekPravaDet" };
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

    public record RekapitulaceSetResponseDto(int Akce, List<OperationResult> Results);
}
