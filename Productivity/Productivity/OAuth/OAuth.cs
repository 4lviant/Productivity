using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RestSharp;
using Productivity.Models;
using System.Linq;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using System.Reflection.PortableExecutable;
using System.Data;

namespace Productivity.OAuthification
{
    public class OAuth : IOAuth
    {
        private IConfiguration Configuration;

        public OAuth(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public async Task<JObject> UsersAuthentificationLogin(string username, string password)
        {
            RestClient Client = new RestClient(Configuration["ApiUrl:URL_AuthGateway"]);
            RestRequest Request = new RestRequest($"api/v1/UsersAuthentification/Login?username={username}&password={password}", Method.POST, DataFormat.Json);
            var response = await Client.ExecuteAsync(Request);
            JObject data = JObject.Parse(response.Content);
            return data;
        }

        public async Task<JObject> GetUserAccountDetail(string username)
        {
            RestClient Client = new RestClient(Configuration["ApiUrl:URL_AuthGateway"]);
            RestRequest Request = new RestRequest($"api/v1/Users/GetProfile/{username}", Method.GET, DataFormat.Json);
            var response = await Client.ExecuteAsync(Request);
            JObject data = JObject.Parse(response.Content);
            return data;
        }
    }
}
