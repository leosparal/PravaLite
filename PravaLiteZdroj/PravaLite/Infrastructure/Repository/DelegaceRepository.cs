using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace PravaLite.Infrastructure.Repository;

public class DelegaceRepository(IOptions<DatabaseOptions> databaseOptions) : BaseRepository(databaseOptions)
{
    public DataView PodrizeneOsoby(string adLogin, string pageName)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var adapter = new SqlDataAdapter("web.spGetOsoby", connection);
        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        adapter.SelectCommand.CommandTimeout = 120;
        adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
        adapter.SelectCommand.Parameters.AddWithValue("@FORM", pageName);
        adapter.SelectCommand.Parameters.AddWithValue("@StejnaFirma", 1);
        connection.Open();
        var ds = new DataSet();
        adapter.Fill(ds);
        var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
        connection.Close();

        return view;
    }

    public DataView PredanePravomoce(string adLogin, string pageName)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var adapter = new SqlDataAdapter("web.spGetPredanePravomoce", connection);
        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        adapter.SelectCommand.CommandTimeout = 120;
        adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
        adapter.SelectCommand.Parameters.AddWithValue("@FORM", pageName);
        connection.Open();
        var ds = new DataSet();
        adapter.Fill(ds);
        var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
        connection.Close();

        return view;
    }

    public List<OperationResult> VratPravomoce(string adLogin, string pageName)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var command = new SqlCommand("web.spVratPravomoceWeb", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        command.Parameters.AddWithValue("@FORM", pageName);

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

    public List<OperationResult> PredejPravomoce(string adLogin, string pageName, int idOsoba, int vlGarance, int vlRozpracovane, int vlSchvalovani, string dtod, string dtdo)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var command = new SqlCommand("web.spPredejPravomoceWeb", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.CommandTimeout = 120;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        command.Parameters.AddWithValue("@FORM", pageName);
        command.Parameters.AddWithValue("@idOsobaZastup", idOsoba);
        command.Parameters.AddWithValue("@mf_prPredatGarance", vlGarance);
        command.Parameters.AddWithValue("@mf_prPredatRozpPoz", vlRozpracovane);
        command.Parameters.AddWithValue("@mf_UcastnitSe", vlSchvalovani);
        command.Parameters.Add(new SqlParameter("@mf_dtZastup_od", SqlDbType.DateTime));
        command.Parameters["@mf_dtZastup_od"].Value = dtod;
        command.Parameters.Add(new SqlParameter("@mf_dtZastup_do", SqlDbType.DateTime));
        command.Parameters["@mf_dtZastup_do"].Value = dtdo;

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
