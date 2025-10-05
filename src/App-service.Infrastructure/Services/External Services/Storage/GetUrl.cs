using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace App_service.Infrastructure.Services.External_Services.Storage;

public class GetUrl(HttpClient client)
{
    private readonly HttpClient _client = client;

    public async Task<string> GetHelloResponseAsync()
    {
        using var response = await _client.GetAsync("api/hello");
        response.EnsureSuccessStatusCode( );
        return await response.Content.ReadAsStringAsync( );
    }


    public async Task<string> GetUploadUrl()
    {
        using var response = await _client.GetAsync("api/Upload/get-url");
        response.EnsureSuccessStatusCode( );
        return await response.Content.ReadAsStringAsync( );
    }


    public async Task<string> UploadImage(IFormFile file)
    {
        using var content = new MultipartFormDataContent( );
        using var fileStream = file.OpenReadStream( );
        using var fileContent = new StreamContent(fileStream);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
        content.Add(fileContent, "file", file.FileName);
        using var response = await _client.PostAsync("api/Upload/upload-image", content);
        response.EnsureSuccessStatusCode( );
        return await response.Content.ReadAsStringAsync( );
    }
    public async Task<string> DeleteImage(string Id)
    {
        using var response = await _client.DeleteAsync($"api/Upload/delete-image/{Id}");
        response.EnsureSuccessStatusCode( );
        return await response.Content.ReadAsStringAsync( );
    }
}
