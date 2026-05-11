using examen_musicstore;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

public class GestorBD
{
    private MySqlConnection conexion;

    public GestorBD()
    {
        MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder();
        builder.Server = "localhost";
        builder.UserID = "root";
        builder.Password = "";
        builder.Database = "musicstore";

     
        conexion = new MySqlConnection(builder.ToString());
    }

    public void Insertar(album p)
    {
        string query = "INSERT INTO album (titulo, artista, anyo, disponible) VALUES (@titulo, @artista, @anyo, @disponible)";

        using (MySqlCommand cmd = new MySqlCommand(query, conexion))
        {
          
            cmd.Parameters.AddWithValue("@titulo", p.Titulo);
            cmd.Parameters.AddWithValue("@artista", p.Artista);
            cmd.Parameters.AddWithValue("@anyo", p.Anyo);
            cmd.Parameters.AddWithValue("@disponible", p.Disponible);

            try
            {
                conexion.Open();
                cmd.ExecuteNonQuery();
            }
            finally
            {
                if (conexion.State == System.Data.ConnectionState.Open)
                {
                    conexion.Close();
                }
            }
        }
    }
    public List<album> ObtenerTodos()
    {
        List<album> listaAlbumes = new List<album>();
        string query = "SELECT * FROM album";

        using (MySqlCommand cmd = new MySqlCommand(query, conexion))
        {
            try
            {
                conexion.Open();
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        album album = new album
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Titulo = reader["titulo"].ToString(),
                            Artista = reader["artista"].ToString(),
                            Anyo = Convert.ToInt32(reader["anyo"]),
                            Disponible = Convert.ToBoolean(reader["disponible"])
                        };

                        listaAlbumes.Add(album);
                    }
                }
            }
            finally
            {
                if (conexion.State == System.Data.ConnectionState.Open)
                {
                    conexion.Close();
                }
            }
        }

        return listaAlbumes;
    }
}