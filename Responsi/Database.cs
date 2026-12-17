using Npgsql;
using Responsi;
using System;
using System.Data;


namespace Responsi
{
    public class Database
    {
        private string connString = "Host=localhost; Port=5433; Username=postgres; Database=responsi";
        private NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connString);
        }
        public void TestConnection()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
            }
        }

        public DataTable Query(string sql)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        public DataTable LoadProyek()
        {
            return Query(@"
                SELECT id_proyek, nama_proyek
                FROM proyek
                ORDER BY id_proyek");
        }

    
        public DataTable LoadDeveloper()
        {
            return Query(@"
                SELECT
                    d.id_dev,
                    d.nama_developer,
                    p.nama_proyek,
                    d.status_kontrak,
                    d.fitur_selesai,
                    d.jumlah_bug,
                    d.id_proyek
                FROM developer d
                JOIN proyek p
                ON d.id_proyek = p.id_proyek
                ORDER BY d.id_dev");
        }
    
    }

}



