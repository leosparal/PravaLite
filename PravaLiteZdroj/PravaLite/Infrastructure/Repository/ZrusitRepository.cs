using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace PravaLite.Infrastructure.Repository;

public class ZrusitRepository(IOptions<DatabaseOptions> databaseOptions) : BaseRepository(databaseOptions)
{
    public DataView PozadavkyKeZruseni(string adLogin, string pageName)
    {
        using (SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString))
        {
            var adapter = new SqlDataAdapter("web.spGetPozadavkyKeZruseni", connection);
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

    public DataView RekapitulaceZruseni(string adLogin, string pageName, string[] osoby, string[] skupiny)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);

        // Založení akce
        SqlCommand command = new SqlCommand("web.spInsertAKCE", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        command.Parameters.AddWithValue("@FORM", pageName);
        command.Parameters.AddWithValue("@TypAkce", 3);
        command.Parameters.Add("@idAkce", SqlDbType.Int).Direction = ParameterDirection.Output;
        connection.Open();
        command.ExecuteNonQuery();
        int idAkce = Convert.ToInt32(command.Parameters["@idAkce"].Value);
        connection.Close();

        // Cyklus pro všechny osoby
        foreach (string idOsoba in osoby)
        {
            command = new SqlCommand("web.spInsertAkcePozadavekPrava", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@ADlogin", adLogin);
            command.Parameters.AddWithValue("@FORM", pageName);
            command.Parameters.AddWithValue("@idAkce", idAkce);
            command.Parameters.AddWithValue("@IdOsoba", Convert.ToInt32(idOsoba));
            //SQLCmd.Parameters.Add("@idPozadavekPrava", SqlDbType.Int).Direction = ParameterDirection.Output;
            command.Parameters.Add("@idAkcePozadavekPrava", SqlDbType.Int).Direction = ParameterDirection.Output;
            connection.Open();
            command.ExecuteNonQuery();
            //int idPozadavekPrava = Convert.ToInt32(SQLCmd.Parameters["@idPozadavekPrava"].Value);
            int idAkcePozadavekPrava = Convert.ToInt32(command.Parameters["@idAkcePozadavekPrava"].Value);
            connection.Close();

            // Cyklus pro všechny skupiny práv
            foreach (string poleSkupina in skupiny)
            {
                command = new SqlCommand("web.spInsertAkcePozadavekPravaDet", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ADlogin", adLogin);
                command.Parameters.AddWithValue("@FORM", pageName);
                command.Parameters.AddWithValue("@idAkce", idAkce);
                //SQLCmd.Parameters.AddWithValue("@idPozadavekPrava", idPozadavekPrava);
                command.Parameters.AddWithValue("@idAkcePozadavekPrava", idAkcePozadavekPrava);
                command.Parameters.AddWithValue("@idPrava", Convert.ToInt32(poleSkupina.Split(':')[0]));
                command.Parameters.AddWithValue("@idSkupinaPrav", Convert.ToInt32(poleSkupina.Split(':')[1]));
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
        }

        SqlDataAdapter adapter = new SqlDataAdapter();
        adapter = new SqlDataAdapter("web.spGetShrnutiAkcePozadavekTable", connection);
        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        adapter.SelectCommand.CommandTimeout = 120;
        adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
        adapter.SelectCommand.Parameters.AddWithValue("@FORM", pageName);
        adapter.SelectCommand.Parameters.AddWithValue("@idAkce", idAkce);
        connection.Open();
        var ds = new DataSet();
        adapter.Fill(ds);
        var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
        connection.Close();

        return view;
    }

    public List<OperationResult> OdesliPozadavekNaZruseni(string adLogin, string pageName, int idPozadavekPrava)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        SetupConnection(connection);

        var command = new SqlCommand("web.spOdesliPozadavekNaZruseni", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        command.Parameters.AddWithValue("@FORM", pageName);
        command.Parameters.AddWithValue("@IdPozadavekPrava", idPozadavekPrava);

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
