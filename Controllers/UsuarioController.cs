using ApiExamenCubos.Helpers;
using ApiExamenCubos.Models;
using ApiExamenCubos.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiExamenCubos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private RepositoryCubos repo;
        private HelperUsuarioToken helper;

        public UsuarioController( RepositoryCubos repo, HelperUsuarioToken helper )
        {
            this.repo = repo;
            this.helper = helper;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> Post( [FromForm] UsuarioCubo user, IFormFile file )
        {
            string nombreImagen = "";

            if ( file != null )
            {
                nombreImagen = await this.repo.UploadImagenUsuarioAsync(file);
            }
            else
            {
                nombreImagen = user.Imagen ?? "default.jpg";
            }

            await this.repo.InsertUsuarioAsync(user.IDUSUARIO, user.NOMBRE, user.EMAIL, user.PASS, nombreImagen);

            return Ok();
        }

        [Authorize]
        [HttpGet("[action]")]
        public async Task<ActionResult<UsuarioCubo>> Perfil()
        {
            UsuarioModel user = this.helper.GetUsuario();
            return await this.repo.FindUsuarioAsync(user.IDUSUARIO);
        }

        [Authorize]
        [HttpGet("[action]")]
        public async Task<ActionResult<List<CompraCubos>>> PedidosUsuario()
        {
            UsuarioModel user = this.helper.GetUsuario();
            return await this.repo.GetPedidosUsuarioAsync(user.IDUSUARIO);
        }

        [Authorize]
        [HttpPost("[action]")]
        public async Task<ActionResult> CreatePedido( CompraCubos compra )
        {
            UsuarioModel user = this.helper.GetUsuario();
            await this.repo.InsertPedidoAsync(compra.IdPedido, compra.IdCubo, user.IDUSUARIO, compra.Fechapedido);
            return Ok();
        }
    }
}
