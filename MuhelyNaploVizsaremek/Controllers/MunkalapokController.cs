using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using MuhelyNaploVizsaremek.Models;

namespace MuhelyNaploVizsaremek.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MunkalapokController : ControllerBase
    {
        private readonly string _connectionString;
        private readonly string[] _statuszok = { "felveve", "folyamatban", "kesz" };

        public MunkalapokController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MuhelynaploDB")!;
        }

        // GET: api/munkalapok
        [HttpGet]
        public IActionResult Osszes()
        {
            List<object> lista = new List<object>();

            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "SELECT m.id, a.rendszam, m.hiba_leiras, m.elvegzett_munka, m.statusz, m.osszeg, m.letrehozva " +
                         "FROM munkalapok m INNER JOIN autok a ON m.auto_id = a.id " +
                         "ORDER BY m.letrehozva DESC";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new
                {
                    id = reader.GetInt32("id"),
                    rendszam = reader.GetString("rendszam"),
                    hibaLeiras = reader.GetString("hiba_leiras"),
                    elvegzettMunka = reader["elvegzett_munka"] as string,
                    statusz = reader.GetString("statusz"),
                    osszeg = reader["osszeg"] as int?,
                    letrehozva = reader.GetDateTime("letrehozva")
                });
            }

            return Ok(lista);
        }

        // GET: api/munkalapok/auto/5
        [HttpGet("auto/{autoId}")]
        public IActionResult AutoMunkalapjai(int autoId)
        {
            List<Munkalap> lista = new List<Munkalap>();

            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "SELECT id, auto_id, hiba_leiras, elvegzett_munka, osszeg, statusz, letrehozva " +
                         "FROM munkalapok WHERE auto_id = @autoId ORDER BY letrehozva DESC";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@autoId", autoId);
            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Munkalap m = new Munkalap();
                m.Id = reader.GetInt32("id");
                m.AutoId = reader.GetInt32("auto_id");
                m.HibaLeiras = reader.GetString("hiba_leiras");
                m.ElvegzettMunka = reader["elvegzett_munka"] as string;
                m.Osszeg = reader["osszeg"] as int?;
                m.Statusz = reader.GetString("statusz");
                m.Letrehozva = reader.GetDateTime("letrehozva");
                lista.Add(m);
            }

            return Ok(lista);
        }

        // POST: api/munkalapok
        [HttpPost]
        public IActionResult UjMunkalap(Munkalap munkalap)
        {
            string hibaLeiras = munkalap.HibaLeiras.Trim();

            if (hibaLeiras == "")
            {
                return BadRequest("A hiba leírása kötelező!");
            }

            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string ellenorzoSql = "SELECT COUNT(*) FROM autok WHERE id = @autoId";
            using MySqlCommand ellenorzo = new MySqlCommand(ellenorzoSql, conn);
            ellenorzo.Parameters.AddWithValue("@autoId", munkalap.AutoId);
            int darab = Convert.ToInt32(ellenorzo.ExecuteScalar());

            if (darab == 0)
            {
                return NotFound("Nincs ilyen autó!");
            }

            string sql = "INSERT INTO munkalapok (auto_id, hiba_leiras) VALUES (@autoId, @hibaLeiras)";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@autoId", munkalap.AutoId);
            cmd.Parameters.AddWithValue("@hibaLeiras", hibaLeiras);
            cmd.ExecuteNonQuery();

            return Ok("Munkalap rögzítve!");
        }

        // PUT: api/munkalapok/5
        [HttpPut("{id}")]
        public IActionResult Modositas(int id, Munkalap munkalap)
        {
            if (!_statuszok.Contains(munkalap.Statusz))
            {
                return BadRequest("Érvénytelen státusz!");
            }

            if (munkalap.Osszeg < 0)
            {
                return BadRequest("Az összeg nem lehet negatív!");
            }

            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "UPDATE munkalapok SET statusz = @statusz, elvegzett_munka = @elvegzettMunka, " +
                         "osszeg = @osszeg WHERE id = @id";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@statusz", munkalap.Statusz);
            cmd.Parameters.AddWithValue("@elvegzettMunka", munkalap.ElvegzettMunka?.Trim());
            cmd.Parameters.AddWithValue("@osszeg", munkalap.Osszeg);
            cmd.Parameters.AddWithValue("@id", id);
            int modositott = cmd.ExecuteNonQuery();

            if (modositott == 0)
            {
                return NotFound("Nincs ilyen munkalap!");
            }

            return Ok("Munkalap módosítva!");
        }

        // DELETE: api/munkalapok/5
        [HttpDelete("{id}")]
        public IActionResult Torles(int id)
        {
            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "DELETE FROM munkalapok WHERE id = @id";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            int torolt = cmd.ExecuteNonQuery();

            if (torolt == 0)
            {
                return NotFound("Nincs ilyen munkalap!");
            }

            return Ok("Munkalap törölve!");
        }
    }
}