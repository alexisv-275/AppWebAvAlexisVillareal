using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using WebApiPoliMusicRestXMLV4.Models;

namespace WebApiPoliMusicRestXMLV4.Repositories
{
    public class SongRepository
    {
        private const string Select = "SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS FROM dbo.TBL_SONG";
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString;

        public List<Song> GetSongs()
        {
            var songs = new List<Song>();
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(Select + " ORDER BY ID_SONG", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                    while (reader.Read())
                        songs.Add(Map(reader));
            }
            return songs;
        }

        public Song GetSongById(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(Select + " WHERE ID_SONG = @Id", connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                connection.Open();
                using (var reader = command.ExecuteReader())
                    return reader.Read() ? Map(reader) : null;
            }
        }

        public int AddSong(Song song)
        {
            const string sql = @"INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH, PLAYS)
                VALUES (@Name, @Path, @Plays); SELECT CAST(SCOPE_IDENTITY() AS int);";
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                AddParameters(command, song);
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        public int UpdateSong(Song song)
        {
            const string sql = @"UPDATE dbo.TBL_SONG SET SONG_NAME = @Name, SONG_PATH = @Path, PLAYS = @Plays
                WHERE ID_SONG = @Id";
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                AddParameters(command, song);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = song.Id;
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public int DeleteSong(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("DELETE FROM dbo.TBL_SONG WHERE ID_SONG = @Id", connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        private static void AddParameters(SqlCommand command, Song song)
        {
            command.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = song.Name;
            command.Parameters.Add("@Path", SqlDbType.VarChar, 255).Value = song.Path;
            command.Parameters.Add("@Plays", SqlDbType.Int).Value = (object)song.Plays ?? DBNull.Value;
        }

        private static Song Map(SqlDataReader reader)
        {
            return new Song
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Path = reader.GetString(2),
                Plays = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3)
            };
        }
    }
}