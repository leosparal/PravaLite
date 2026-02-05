using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Text.RegularExpressions;

namespace PravaLite.Infrastructure.Repository;

public class VpnRepository(IOptions<DatabaseOptions> databaseOptions) : BaseRepository(databaseOptions)
{
    public DataView Externisti(string adLogin, string pageName)
    {
        using (SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString))
        {
            var adapter = new SqlDataAdapter("web.spGetPodrizeneOsobyExtVPN", connection);
            adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
            adapter.SelectCommand.CommandTimeout = 120;
            adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
            adapter.SelectCommand.Parameters.AddWithValue("@FORM", pageName);
            adapter.SelectCommand.Parameters.AddWithValue("@idOsoba", 0);
            connection.Open();
            var ds = new DataSet();
            adapter.Fill(ds);
            var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
            connection.Close();

            return view;
        }
    }

    public List<OperationResult> ZapniVpnExt(string adLogin, string pageName, int idOsoba, string dtDo, string tmDo, string poznamka)
    {
        var timeExpression = new Regex(@"^(?:0?[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$");
        if (!timeExpression.IsMatch(tmDo))
        {
            throw new FormatException("Bad time format!");
        }

        var parsedTimeArray = tmDo.Split(":");
        var dtTmDo = new DateTime(1900, 1, 1)
            .AddHours(Convert.ToInt32(parsedTimeArray[0]))
            .AddMinutes(Convert.ToInt32(parsedTimeArray[1]));

        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        SetupConnection(connection);

        var command = new SqlCommand("web.spZapniVPNExt", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.CommandTimeout = 120;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        command.Parameters.AddWithValue("@FORM", pageName);
        command.Parameters.AddWithValue("@idOsoba", idOsoba);
        command.Parameters.Add(new SqlParameter("@ZapnutoDoData", SqlDbType.DateTime));
        command.Parameters["@ZapnutoDoData"].Value = dtDo;
        command.Parameters.Add(new SqlParameter("@ZapnutoDoCasu", SqlDbType.DateTime));
        command.Parameters["@ZapnutoDoCasu"].Value = dtTmDo;
        command.Parameters.AddWithValue("@PoznamkaDuvod ", poznamka);

        try
        {
            connection.Open();
            command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            results.Add(new OperationResult(false, ex.Message));
        }
        finally
        {
            connection.Close();
        }

        return results;
    }
}