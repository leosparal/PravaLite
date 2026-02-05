using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace PravaLite.Infrastructure.Repository;

public class CommonRepository(IOptions<DatabaseOptions> databaseOptions) : BaseRepository(databaseOptions)
{
    public List<OperationResult> UpresneniPozadavku(int idDetail, string text)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        SetupConnection(connection);

        var command = new SqlCommand("web.spInsertUpresneniPozadavku", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@idAkcePozadavekPravaDet", idDetail);
        command.Parameters.AddWithValue("@PozadovaneUpresneni", text);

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

    public List<OperationResult> ZpracujAkci(string adLogin, string pageName, int idAkce, string text)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        SetupConnection(connection);

        var command = new SqlCommand("web.spZpracujAkci", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        command.Parameters.AddWithValue("@FORM", pageName);
        command.Parameters.AddWithValue("@idAkce", idAkce);
        command.Parameters.AddWithValue("@mf_vzkaz", text);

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

    public DataView PodrizeneOsoby(string adLogin, string pageName)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var adapter = new SqlDataAdapter("web.spGetPodrizeneOsoby", connection);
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

    public DataView AktivniSkupinaPrav(string adLogin, string pageName)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var adapter = new SqlDataAdapter("web.spGetAktivSkupinaPrav", connection);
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
}
