using Npgsql;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace exam
{
    public class DbHelper
    {
        private readonly string _connectionString = "Host=localhost;Database=elipsdraw;Username=postgres;Password=arial324";

        public async Task SaveEllipseAsync(Elips ellipse)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            var sql = "INSERT INTO ellipses (x, y, width, height, color) VALUES (@x, @y, @width, @height, @color)";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("x", ellipse.X);
            cmd.Parameters.AddWithValue("y", ellipse.Y);
            cmd.Parameters.AddWithValue("width", ellipse.Width);
            cmd.Parameters.AddWithValue("height", ellipse.Height);
            cmd.Parameters.AddWithValue("color", ellipse.Color);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<List<Elips>> LoadEllipsesAsync()
        {
            var ellipses = new List<Elips>();
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync();

            var sql = "SELECT id, x, y, width, height, color FROM ellipses ORDER BY created_at DESC";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                ellipses.Add(new Elips
                {
                    Id = reader.GetInt32(0),
                    X = reader.GetDouble(1),
                    Y = reader.GetDouble(2),
                    Width = reader.GetDouble(3),
                    Height = reader.GetDouble(4),
                    Color = reader.GetString(5)
                });
            }
            return ellipses;
        }
    }
}

