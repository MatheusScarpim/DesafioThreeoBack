namespace DesafioThreeo.Service
{
    public interface IBlobService
    {
        Task<string> UploadFileAsync(IFormFile file);
    }
}
