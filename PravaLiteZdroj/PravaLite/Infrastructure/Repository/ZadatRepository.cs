using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace PravaLite.Infrastructure.Repository;

public class ZadatRepository(IOptions<DatabaseOptions> databaseOptions) : BaseRepository(databaseOptions)
{
    public DataView Vzory(string adLogin, string pageName)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var adapter = new SqlDataAdapter("web.spGetAktivVzor", connection);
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

    public DataView PravaVzoru(string adLogin, string pageName, int idVzor)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        var adapter = new SqlDataAdapter("web.spGetPravaInVzor", connection);
        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        adapter.SelectCommand.CommandTimeout = 120;
        adapter.SelectCommand.Parameters.AddWithValue("@ADlogin", adLogin);
        adapter.SelectCommand.Parameters.AddWithValue("@FORM", pageName);
        adapter.SelectCommand.Parameters.AddWithValue("@idVzor", idVzor);
        connection.Open();
        var ds = new DataSet();
        adapter.Fill(ds);
        var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
        connection.Close();

        return view;
    }

    public (int akce, List<OperationResult> results) RekapitulaceZadosti(string adLogin, string pageName, string[] osoby, string[] skupiny)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);
        SetupConnection(connection);
        // Založení akce
        SqlCommand command = new SqlCommand("web.spInsertAKCE", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        command.Parameters.AddWithValue("@FORM", pageName);
        command.Parameters.AddWithValue("@TypAkce", 2);
        command.Parameters.Add("@idAkce", SqlDbType.Int).Direction = ParameterDirection.Output;

        int idAkce = 0;
        try
        {
            connection.Open();
            command.ExecuteNonQuery();
            idAkce = Convert.ToInt32(command.Parameters["@idAkce"].Value);
            connection.Close();
        }
        catch (Exception ex)
        {
            results.Add(new OperationResult(false, ex.Message));
        }
        finally
        {
            connection.Close();
        }

        if (idAkce == 0)
        {
            return (idAkce, results);
        }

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
            foreach (string idSkupinaPrav in skupiny)
            {
                command = new SqlCommand("web.spInsertAkcePozadavekPravaDet", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ADlogin", adLogin);
                command.Parameters.AddWithValue("@FORM", pageName);
                command.Parameters.AddWithValue("@idAkce", idAkce);
                //SQLCmd.Parameters.AddWithValue("@idPozadavekPrava", idPozadavekPrava);
                command.Parameters.AddWithValue("@idAkcePozadavekPrava", idAkcePozadavekPrava);
                command.Parameters.AddWithValue("@idSkupinaPrav", Convert.ToInt32(idSkupinaPrav));

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                }
                catch (Exception ex)
                {
                    results.Add(new OperationResult(false, ex.Message));
                }
                finally
                {
                    connection.Close();
                }
            }
        }

        command = new SqlCommand("web.spGetShrnutiAkcePozadavekTable", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ADlogin", adLogin);
        command.Parameters.AddWithValue("@FORM", pageName);
        command.Parameters.AddWithValue("@idAkce", idAkce);
        try
        {
            connection.Open();
            command.ExecuteNonQuery();
            connection.Close();
        }
        catch (Exception ex)
        {
            results.Add(new OperationResult(false, ex.Message));
        }
        finally
        {
            connection.Close();
        }

        return (idAkce, results);
    }

    public DataView RekapitulaceZadostiShrnuti(int idAkce)
    {
        using SqlConnection connection = new SqlConnection(_databaseOptions.ConnectionString);

        SqlDataAdapter adapter = new SqlDataAdapter();
        adapter = new SqlDataAdapter("spGetJenShrnutiAkce", connection);
        adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        adapter.SelectCommand.CommandTimeout = 120;
        adapter.SelectCommand.Parameters.AddWithValue("@idAkce", idAkce);
        connection.Open();
        var ds = new DataSet();
        adapter.Fill(ds);
        var view = new DataView(ds.Tables[ds.Tables.Count - 1]);
        connection.Close();

        return view;
    }
}