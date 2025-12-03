using DTO;
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;


namespace ClientService
{
    public class RegieMasterClient : GenericClient
    {
        readonly string? baseUrl;
        string BaseApiUrl => $"{baseUrl}";
        string BaseApiFixture => $"{BaseApiUrl}/fixtures";
        string BaseApiScene => $"{BaseApiUrl}/scenes";
        string BaseApiSequence => $"{BaseApiUrl}/sequences";
        string BaseAuthentificationUrl => $"{BaseApiUrl}/authentifications";

        public RegieMasterClient(HttpClient httpClient ,string baseUrl = @"https://codefirst.iut.uca.fr/kubernetes/iut-inf63-projets-etudiants-sae-assistant-regie/regie-master/")
            : base(httpClient)
        {
            this.baseUrl = baseUrl;
        }

        class JwtJson
        {
            public string? TokenType { get; set; }
            public string? AccessToken { get; set; }
            public int ExpiresIn { get; set; }
            public string? RefreshToken { get; set; }
        }

        class InputLogin
        {
            public string? Email { get; set; }
            public string? Password { get; set; }
        }

        string RouteLoginJwt => $"{BaseAuthentificationUrl}/login?useCookies=false";
        string RouteLoginCookies => $"{BaseAuthentificationUrl}/login?useCookies=true";

        string? AccessToken { get; set; }

        public async Task Login(string username, string password, bool useCookies = false)
        {
            if (useCookies)
            {
                _ = await PostItem<InputLogin>(RouteLoginCookies, new InputLogin { Email = username, Password = password });
            }
            else
            {
                JwtJson? json = await PostItem<InputLogin, JwtJson>(RouteLoginJwt, new InputLogin { Email = username, Password = password });
                AccessToken = json?.AccessToken;
                HttpClient.DefaultRequestHeaders.Authorization
                        = new AuthenticationHeaderValue("Bearer", AccessToken);
            }
        }

        string RouteGetFixture => "{0}?index={1}&count={2}&criteria={3}";
        public async Task<IEnumerable<FixtureDTO>> GetFixture(int index, int count, string criteria)
        {
            string route = string.Format(RouteGetFixture, BaseApiFixture, index, count, criteria);
            var result = await GetFromRoute<IEnumerable<FixtureDTO>>(route);
            return result;
        }

        string RoutePostFixture => "{0}";
        public async Task<FixtureDTO?> PostFixture(FixtureDTO fixture)
        {
            string route = string.Format(RoutePostFixture,  BaseApiFixture);
            return await PostItem(route, fixture);
        }

        string RoutePutFixture => "{0}?id={1}";
        public async Task<FixtureDTO?> PutFixture(int id, FixtureDTO fixture)
        {
            string route = string.Format(RoutePutFixture, BaseApiFixture, id);
            return await PutItem(route, fixture);
        }

        string RouteDeleteFixture => "{0}?id={1}";
        public async Task<bool> DeleteFixture(int id)
        {
            string route = string.Format(RouteDeleteFixture, BaseApiFixture, id);
            return await DeleteItem(route);
        }


        string RouteGetScene => "{0}/GET/scene?index={1}&count={2}&criteria={3}";
        public async Task<IEnumerable<SceneDTO>?> GetScene(int index, int count, string criteria)
        {
            string route = string.Format(RouteGetScene, BaseApiScene, index, count, criteria);
            var result = await GetFromRoute<IEnumerable<SceneDTO>>(route);
            return result;
        }

        string RoutePostScene => "{0}/POST/scene";
        public async Task<SceneDTO?> PostScene(SceneDTO scene)
        {
            string route = string.Format(RoutePostScene, BaseApiScene);
            return await PostItem(route, scene);
        }

        string RoutePutScene => "{0}/PUT/scene?id={1}";
        public async Task<SceneDTO?> PutScene(int id, SceneDTO scene)
        {
            string route = string.Format(RoutePutScene, BaseApiScene, id);
            return await PutItem(route, scene);
        }

        string RouteDeleteScene => "{0}/DELETE/scene?id={1}";
        public async Task<bool> DeleteScene(int id)
        {
            string route = string.Format(RouteDeleteScene, BaseApiScene, id);
            return await DeleteItem(route);
        }

        string RouteGetSequence => "{0}/GET/sequence?index={1}&count={2}&criteria={3}";
        public async Task<IEnumerable<SequenceDTO>?> GetSequence(int index, int count, string criteria)
        {
            string route = string.Format(RouteGetSequence, BaseApiSequence, index, count, criteria);
            var result = await GetFromRoute<IEnumerable<SequenceDTO>>(route);
            return result;
        }

        string RoutePostSequence => "{0}/POST/sequence";
        public async Task<SequenceDTO?> PostSequence(SequenceDTO sequence)
        {
            string route = string.Format(RoutePostSequence, BaseApiSequence);
            return await PostItem(route, sequence);
        }

        string RoutePutSequence => "{0}/PUT/sequence?id={1}";
        public async Task<SequenceDTO?> PutSequence(int id, SequenceDTO sequence)
        {
            string route = string.Format(RoutePutSequence, BaseApiSequence ,id);
            return await PutItem(route, sequence);
        }

        string RouteDeleteSequence => "{0}/DELETE/sequence?id={1}";
        public async Task<bool> DeleteSequence(int id)
        {
            string route = string.Format(RouteDeleteSequence, BaseApiSequence, id);
            return await DeleteItem(route);
        }


    }
}
