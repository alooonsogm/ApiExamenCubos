using ApiExamenCubos.Models;
using Newtonsoft.Json;
using System.Security.Claims;

namespace ApiExamenCubos.Helpers
{
    public class HelperUsuarioToken
    {
        private IHttpContextAccessor contextAccessor;

        public HelperUsuarioToken( IHttpContextAccessor contextAccessor )
        {
            this.contextAccessor = contextAccessor;
        }

        public UsuarioModel GetUsuario()
        {
            Claim claim = this.contextAccessor.HttpContext.User.FindFirst(z => z.Type == "UserData");
            string jsonCifrado = claim.Value;
            string jsonUsuario = HelperCifrado.DescifrarString(jsonCifrado);
            UsuarioModel user = JsonConvert.DeserializeObject<UsuarioModel>(jsonUsuario);
            return user;
        }
    }
}
