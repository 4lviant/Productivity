using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Productivity.Models;

namespace Productivity.OAuthification
{
    public interface IOAuth
    {
        Task<JObject> UsersAuthentificationLogin(string email, string password);
        Task<JObject> GetUserAccountDetail(string username);
    }
}
