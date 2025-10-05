using App_service.Infrastructure.Services.External_Services.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App_service.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageUpload(GetUrl url) : ControllerBase
    {
        private readonly GetUrl _url = url;

        [HttpGet("GetHelloRequestUrl")]
        public async Task<string> GetHelloRequestUrl() => await _url.GetHelloResponseAsync( );
        [HttpGet("GetUploadUrl")]
        public async Task<string> GetUploadUrl() => await _url.GetUploadUrl( );

        [HttpPost("UploadImage")]
        public async Task<string> UploadImage(IFormFile file) => await _url.UploadImage(file);

        [HttpDelete("DeleteImage/{Id}")]
        public async Task<string> DeleteImage(string Id) => await _url.DeleteImage(Id);
    }


}
