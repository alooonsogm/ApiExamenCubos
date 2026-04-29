using ApiExamenCubos.Data;
using ApiExamenCubos.Models;
using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using Azure.Storage.Sas;

namespace ApiExamenCubos.Repositories
{
    public class RepositoryCubos
    {
        private CubosContext context;
        private BlobServiceClient client;

        public RepositoryCubos( CubosContext context, BlobServiceClient client )
        {
            this.context = context;
            this.client = client;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {
            List<Cubo> cubos = await context.Cubo.ToListAsync();
            BlobContainerClient containerClient = this.client.GetBlobContainerClient("cubosexamen");

            foreach ( Cubo cubo in cubos )
            {
                BlobClient blobClient = containerClient.GetBlobClient(cubo.Imagen);
                cubo.Imagen = blobClient.Uri.AbsoluteUri;
            }

            return cubos;
        }

        public async Task<List<Cubo>> GetCubosByMarcaAsync( string marca )
        {
            var consulta = from datos in this.context.Cubo where datos.Marca == marca select datos;
            return await consulta.ToListAsync();
        }

        public async Task InsertUsuarioAsync( int id, string nombre, string email, string password, string imagen )
        {
            UsuarioCubo user = new UsuarioCubo();
            user.IDUSUARIO = id;
            user.NOMBRE = nombre;
            user.EMAIL = email;
            user.PASS = password;
            user.Imagen = imagen;
            await this.context.UsuarioCubo.AddAsync(user);
            await this.context.SaveChangesAsync();
        }

        public async Task<UsuarioCubo> LogInUsuarioAsync( string correo, string password )
        {
            return await this.context.UsuarioCubo.Where(x => x.EMAIL == correo && x.PASS == password).FirstOrDefaultAsync();
        }

        public async Task<UsuarioCubo> FindUsuarioAsync( int id )
        {
            UsuarioCubo user = await context.UsuarioCubo.FirstOrDefaultAsync(x => x.IDUSUARIO == id);

            if ( user != null && !string.IsNullOrEmpty(user.Imagen) )
            {
                BlobContainerClient containerClient = this.client.GetBlobContainerClient("usuariosexamen");
                BlobClient blobClient = containerClient.GetBlobClient(user.Imagen);

                if ( blobClient.CanGenerateSasUri )
                {
                    BlobSasBuilder sasBuilder = new BlobSasBuilder()
                    {
                        BlobContainerName = containerClient.Name,
                        BlobName = blobClient.Name,
                        Resource = "b",
                        ExpiresOn = DateTimeOffset.UtcNow.AddHours(2)
                    };

                    sasBuilder.SetPermissions(BlobSasPermissions.Read);

                    Uri sasUri = blobClient.GenerateSasUri(sasBuilder);
                    user.Imagen = sasUri.ToString();
                }
                else
                {
                    user.Imagen = blobClient.Uri.AbsoluteUri;
                }
            }

            return user;
        }

        public async Task<List<CompraCubos>> GetPedidosUsuarioAsync( int id )
        {
            var consulta = from datos in this.context.CompraCubos where datos.IdUsuario == id select datos;
            return await consulta.ToListAsync();
        }

        public async Task InsertPedidoAsync( int idPedido, int idCubo, int idUsuario, DateTime fechapedido )
        {
            CompraCubos pedido = new CompraCubos();
            pedido.IdPedido = idPedido;
            pedido.IdCubo = idCubo;
            pedido.IdUsuario = idUsuario;
            pedido.Fechapedido = fechapedido;
            await this.context.CompraCubos.AddAsync(pedido);
            await this.context.SaveChangesAsync();
        }

        public async Task<string> UploadImagenUsuarioAsync( IFormFile fichero )
        {
            BlobContainerClient containerClient = this.client.GetBlobContainerClient("usuariosexamen");

            string fileName = fichero.FileName;
            BlobClient blobClient = containerClient.GetBlobClient(fileName);

            using ( Stream stream = fichero.OpenReadStream() )
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }

            return fileName;
        }
    }
}
