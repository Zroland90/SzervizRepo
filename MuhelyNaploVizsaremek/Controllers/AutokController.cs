using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using MuhelyNaploVizsaremek.Models;

namespace MuhelyNaploVizsaremek.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutokController : ControllerBase
    {
        private readonly string _connectionString;

        public AutokController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MuhelynaploDB")!;
        }

        // GET: api/autok
        [HttpGet]
        public IActionResult Osszes()
        {
            List<Auto> lista = new List<Auto>();

            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "SELECT id, felhasznalo_id, rendszam, marka, tipus FROM autok ORDER BY rendszam";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Auto a = new Auto();
                a.Id = reader.GetInt32("id");
                a.FelhasznaloId = reader.GetInt32("felhasznalo_id");
                a.Rendszam = reader.GetString("rendszam");
                a.Marka = reader.GetString("marka");
                a.Tipus = reader.GetString("tipus");
                lista.Add(a);
            }

            return Ok(lista);
        }

        // GET: api/autok/felhasznalo/5
        [HttpGet("felhasznalo/{felhasznaloId}")]
        public IActionResult FelhasznaloAutoi(int felhasznaloId)
        {
            List<Auto> lista = new List<Auto>();

            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "SELECT id, felhasznalo_id, rendszam, marka, tipus FROM autok " +
                         "WHERE felhasznalo_id = @felhasznaloId ORDER BY rendszam";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@felhasznaloId", felhasznaloId);
            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Auto a = new Auto();
                a.Id = reader.GetInt32("id");
                a.FelhasznaloId = reader.GetInt32("felhasznalo_id");
                a.Rendszam = reader.GetString("rendszam");
                a.Marka = reader.GetString("marka");
                a.Tipus = reader.GetString("tipus");
                lista.Add(a);
            }

            return Ok(lista);
        }

        // POST: api/autok
        [HttpPost]
        public IActionResult UjAuto(Auto auto)
        {
            string rendszam = auto.Rendszam.Trim().ToUpper();
            string marka = auto.Marka.Trim();
            string tipus = auto.Tipus.Trim();

            if (rendszam == "" || marka == "" || tipus == "")
            {
                return BadRequest("Minden mező kitöltése kötelező!");
            }

            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string ellenorzoSql = "SELECT COUNT(*) FROM autok WHERE rendszam = @rendszam";
            using MySqlCommand ellenorzo = new MySqlCommand(ellenorzoSql, conn);
            ellenorzo.Parameters.AddWithValue("@rendszam", rendszam);
            int darab = Convert.ToInt32(ellenorzo.ExecuteScalar());

            if (darab > 0)
            {
                return Conflict("Ez a rendszám már szerepel a rendszerben!");
            }

            string sql = "INSERT INTO autok (felhasznalo_id, rendszam, marka, tipus) " +
                         "VALUES (@felhasznaloId, @rendszam, @marka, @tipus)";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@felhasznaloId", auto.FelhasznaloId);
            cmd.Parameters.AddWithValue("@rendszam", rendszam);
            cmd.Parameters.AddWithValue("@marka", marka);
            cmd.Parameters.AddWithValue("@tipus", tipus);
            cmd.ExecuteNonQuery();

            return Ok("Az autó rögzítve!");
        }

        // DELETE: api/autok/5
        [HttpDelete("{id}")]
        public IActionResult Torles(int id)
        {
            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string munkalapSql = "DELETE FROM munkalapok WHERE auto_id = @id";
            using MySqlCommand munkalapCmd = new MySqlCommand(munkalapSql, conn);
            munkalapCmd.Parameters.AddWithValue("@id", id);
            munkalapCmd.ExecuteNonQuery();

            string sql = "DELETE FROM autok WHERE id = @id";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            int torolt = cmd.ExecuteNonQuery();

            if (torolt == 0)
            {
                return NotFound("Nincs ilyen autó!");
            }

            return Ok("Az autó törölve!");
        }
    }
}