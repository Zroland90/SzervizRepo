using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using MuhelyNaploVizsaremek.Models;

namespace MuhelyNaploVizsaremek.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly string _connectionString;
        private readonly string _szereloKod;

        public AuthController(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MuhelynaploDB")!;
            _szereloKod = config["SzereloKod"]!;
        }

        // POST: api/auth/regisztracio
        [HttpPost("regisztracio")]
        public IActionResult Regisztracio(RegisztracioKeres keres)
        {
            string nev = keres.Nev.Trim();
            string email = keres.Email.Trim().ToLower();
            string telefonszam = keres.Telefonszam.Trim();

            if (nev == "" || email == "" || telefonszam == "" || keres.Jelszo == "")
            {
                return BadRequest("Minden mező kitöltése kötelező!");
            }

            if (keres.Jelszo.Length < 6)
            {
                return BadRequest("A jelszónak legalább 6 karakterből kell állnia!");
            }

            if (keres.Szerepkor != "ugyfel" && keres.Szerepkor != "szerelo")
            {
                return BadRequest("Érvénytelen szerepkör!");
            }

            if (keres.Szerepkor == "szerelo" && keres.SzereloKod != _szereloKod)
            {
                return BadRequest("Hibás szerelői kód!");
            }

            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string ellenorzoSql = "SELECT COUNT(*) FROM felhasznalok WHERE email = @email";
            using MySqlCommand ellenorzo = new MySqlCommand(ellenorzoSql, conn);
            ellenorzo.Parameters.AddWithValue("@email", email);
            int darab = Convert.ToInt32(ellenorzo.ExecuteScalar());

            if (darab > 0)
            {
                return Conflict("Ezzel az email címmel már regisztráltak!");
            }

            string jelszoHash = BCrypt.Net.BCrypt.HashPassword(keres.Jelszo);

            string sql = "INSERT INTO felhasznalok (nev, email, telefonszam, jelszo_hash, szerepkor) " +
                         "VALUES (@nev, @email, @telefonszam, @jelszoHash, @szerepkor)";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nev", nev);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@telefonszam", telefonszam);
            cmd.Parameters.AddWithValue("@jelszoHash", jelszoHash);
            cmd.Parameters.AddWithValue("@szerepkor", keres.Szerepkor);
            cmd.ExecuteNonQuery();

            return Ok("Sikeres regisztráció!");
        }

        // POST: api/auth/bejelentkezes
        [HttpPost("bejelentkezes")]
        public IActionResult Bejelentkezes(BejelentkezesKeres keres)
        {
            using MySqlConnection conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "SELECT id, nev, jelszo_hash, szerepkor FROM felhasznalok WHERE email = @email";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@email", keres.Email.Trim().ToLower());
            using MySqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read() || !BCrypt.Net.BCrypt.Verify(keres.Jelszo, reader.GetString("jelszo_hash")))
            {
                return Unauthorized("Hibás email vagy jelszó!");
            }

            return Ok(new
            {
                id = reader.GetInt32("id"),
                nev = reader.GetString("nev"),
                szerepkor = reader.GetString("szerepkor")
            });
        }
    }
}