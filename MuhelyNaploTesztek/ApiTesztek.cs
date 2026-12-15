using System.Net;
using System.Net.Http.Json;

namespace MuhelyNaploTesztek
{
    public class ApiTesztek
    {
        private readonly HttpClient kliens = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5209")
        };

        private static string VeletlenEmail()
        {
            return "teszt" + Guid.NewGuid().ToString("N").Substring(0, 8) + "@teszt.hu";
        }

        [Fact]
        public async Task Bejelentkezes_JoJelszoval_200()
        {
            var valasz = await kliens.PostAsJsonAsync("/api/auth/bejelentkezes",
                new { email = "bela@email.hu", jelszo = "titok123" });

            Assert.Equal(HttpStatusCode.OK, valasz.StatusCode);
        }

        [Fact]
        public async Task Bejelentkezes_RosszJelszoval_401()
        {
            var valasz = await kliens.PostAsJsonAsync("/api/auth/bejelentkezes",
                new { email = "bela@email.hu", jelszo = "rosszjelszo" });

            Assert.Equal(HttpStatusCode.Unauthorized, valasz.StatusCode);
        }

        [Fact]
        public async Task Regisztracio_UjUgyfel_200()
        {
            var valasz = await kliens.PostAsJsonAsync("/api/auth/regisztracio",
                new { nev = "Teszt Elek", email = VeletlenEmail(), telefonszam = "06301234567", jelszo = "teszt123", szerepkor = "ugyfel" });

            Assert.Equal(HttpStatusCode.OK, valasz.StatusCode);
        }

        [Fact]
        public async Task Regisztracio_FoglaltEmaillel_409()
        {
            var valasz = await kliens.PostAsJsonAsync("/api/auth/regisztracio",
                new { nev = "Teszt Elek", email = "bela@email.hu", telefonszam = "06301234567", jelszo = "teszt123", szerepkor = "ugyfel" });

            Assert.Equal(HttpStatusCode.Conflict, valasz.StatusCode);
        }

        [Fact]
        public async Task Regisztracio_RovidJelszoval_400()
        {
            var valasz = await kliens.PostAsJsonAsync("/api/auth/regisztracio",
                new { nev = "Teszt Elek", email = VeletlenEmail(), telefonszam = "06301234567", jelszo = "abc", szerepkor = "ugyfel" });

            Assert.Equal(HttpStatusCode.BadRequest, valasz.StatusCode);
        }

        [Fact]
        public async Task Regisztracio_RosszSzereloKoddal_400()
        {
            var valasz = await kliens.PostAsJsonAsync("/api/auth/regisztracio",
                new { nev = "Teszt Szerelo", email = VeletlenEmail(), telefonszam = "06301234567", jelszo = "teszt123", szerepkor = "szerelo", szereloKod = "rosszkod" });

            Assert.Equal(HttpStatusCode.BadRequest, valasz.StatusCode);
        }

        [Fact]
        public async Task Regisztracio_ErvenytelenSzerepkorrel_400()
        {
            var valasz = await kliens.PostAsJsonAsync("/api/auth/regisztracio",
                new { nev = "Teszt Admin", email = VeletlenEmail(), telefonszam = "06301234567", jelszo = "teszt123", szerepkor = "admin" });

            Assert.Equal(HttpStatusCode.BadRequest, valasz.StatusCode);
        }

        [Fact]
        public async Task Auto_FoglaltRendszammal_409()
        {
            var valasz = await kliens.PostAsJsonAsync("/api/autok",
                new { felhasznaloId = 1, rendszam = "ABC-123", marka = "Ford", tipus = "Focus" });

            Assert.Equal(HttpStatusCode.Conflict, valasz.StatusCode);
        }

        [Fact]
        public async Task Autok_FelhasznaloAutoi_200()
        {
            var valasz = await kliens.GetAsync("/api/autok/felhasznalo/1");

            Assert.Equal(HttpStatusCode.OK, valasz.StatusCode);
        }

        [Fact]
        public async Task Munkalapok_Osszes_200()
        {
            var valasz = await kliens.GetAsync("/api/munkalapok");

            Assert.Equal(HttpStatusCode.OK, valasz.StatusCode);
        }

        [Fact]
        public async Task Munkalap_ErvenytelenStatusszal_400()
        {
            var valasz = await kliens.PutAsJsonAsync("/api/munkalapok/1",
                new { statusz = "elveszett", elvegzettMunka = (string?)null, osszeg = (int?)null });

            Assert.Equal(HttpStatusCode.BadRequest, valasz.StatusCode);
        }
    }
}