using Microsoft.AspNetCore.Mvc;
using PravaLite.Infrastructure;
using PravaLite.Infrastructure.Repository;
using System.Data;

namespace PravaLite.Controllers;

[ApiController]
[Route("data/databaze/")]
public class databazeController : ControllerBase
{
    public readonly LoggedUser _currentUser;
    private readonly DatabaseRepository _databazeRepository;

    private const string pageName = "delegace-prav";

    public databazeController(
        LoggedUser currentUser,
        DatabaseRepository databazeRepository)
    {
        _currentUser = currentUser;
        _databazeRepository = databazeRepository;
    }

    [HttpGet("databaze-seznam")]
    public ActionResult<string> DatabazeSeznam()
    {
        int aktivni = Convert.ToInt32(HttpContext.Request.Query["aktivni"]);

        var view = _databazeRepository.MojeLoginy(_currentUser.Login, pageName, aktivni);

        string[] PozadovanePolozky = { "IdOsobaAplikaceLogin", "idAplikace", "idOsoba", "NazevAplikace", "Osobalogin", "dtLoginOd", "Stav" };
        string json = "{ \"data\": [";
        int y = 0;
        foreach (DataRowView Udaj in view)
        {
            json += "{";
            for (int i = 0; i < PozadovanePolozky.Length; i++)
            {
                string identifikator = PozadovanePolozky[i];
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

    [HttpPost("login-akce")]
    [ValidateAntiForgeryToken]
    public ActionResult<string> LoginAkce()
    {
        try
        {
            string typAkce = SharedFunctions.StripHTML(Convert.ToString(HttpContext.Request.Form["typ"]));
            string cisloPozadavku = SharedFunctions.StripHTML(Convert.ToString(HttpContext.Request.Form["pozadavek"]));
            string poznamka = SharedFunctions.StripHTML(Convert.ToString(HttpContext.Request.Form["poznamka"]));
            string noveHeslo = SharedFunctions.StripHTML(Convert.ToString(HttpContext.Request.Form["heslo"]));
            string[] databaze = SharedFunctions.StripHTML(Convert.ToString(HttpContext.Request.Form["databaze"])).Split(',');

            var tbl = new DataTable();
            tbl.Columns.Add("IdOsobaAplikaceLogin", typeof(long));
            tbl.Columns.Add("vlTyp_DbLoginAkce", typeof(string));
            tbl.Columns.Add("NewPassword", typeof(string));
            tbl.Columns.Add("CisloPozadavku", typeof(string));
            tbl.Columns.Add("Poznamka", typeof(string));
            foreach (var db in databaze)
            {
                tbl.Rows.Add(Convert.ToInt64(db), typAkce, noveHeslo, cisloPozadavku, poznamka);
            }

            string response = _databazeRepository.DbLoginAkce(_currentUser.Login, pageName, tbl);

            return response;
        }
        catch (Exception exp)
        {
            return exp.Message;
        }
    }
}
