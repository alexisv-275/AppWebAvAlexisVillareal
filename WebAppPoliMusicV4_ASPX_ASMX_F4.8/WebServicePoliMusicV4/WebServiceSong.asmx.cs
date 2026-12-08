using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class WebServiceSong : WebService
    {
        private const string SelectSongs =
            "SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS FROM dbo.TBL_SONG ORDER BY ID_SONG";

        [WebMethod]
        public DataSet ReadDataSet()
        {
            var result = new DataSet();
            using (var connection = OpenConnection())
            using (var adapter = new SqlDataAdapter(SelectSongs, connection))
                adapter.Fill(result, "TBL_SONG");
            return result;
        }

        [WebMethod]
        public List<Song> Read()
        {
            var songs = new List<Song>();
            using (var connection = OpenConnection())
            using (var command = new SqlCommand(SelectSongs, connection))
            using (var reader = command.ExecuteReader())
                while (reader.Read())
                    songs.Add(new Song
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Path = reader.GetString(2),
                        Plays = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3)
                    });
            return songs;
        }

        [WebMethod]
        public int Create(string name, string path)
        {
            return Save("INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH) VALUES (@Name, @Path)",
                null, name, path);
        }

        [WebMethod]
        public int Update(int idSong, string name, string path)
        {
            ValidateId(idSong);
            return Save("UPDATE dbo.TBL_SONG SET SONG_NAME=@Name, SONG_PATH=@Path WHERE ID_SONG=@Id",
                idSong, name, path);
        }

        [WebMethod]
        public int Delete(int idSong)
        {
            ValidateId(idSong);
            using (var connection = OpenConnection())
            using (var command = new SqlCommand("DELETE FROM dbo.TBL_SONG WHERE ID_SONG=@Id", connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = idSong;
                return command.ExecuteNonQuery();
            }
        }

        private static int Save(string sql, int? id, string name, string path)
        {
            name = ValidateText(name, 50, "name");
            path = ValidateText(path, 255, "path");
            using (var connection = OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = name;
                command.Parameters.Add("@Path", SqlDbType.VarChar, 255).Value = path;
                if (id.HasValue)
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = id.Value;
                return command.ExecuteNonQuery();
            }
        }

        private static string ValidateText(string value, int maxLength, string field)
        {
            value = (value ?? string.Empty).Trim();
            if (value.Length == 0 || value.Length > maxLength)
                throw new ArgumentException("El valor es obligatorio y debe respetar el tamaño de la columna.", field);
            return value;
        }

        private static void ValidateId(int id)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException("idSong");
        }

        private static SqlConnection OpenConnection()
        {
            var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }
    }
}