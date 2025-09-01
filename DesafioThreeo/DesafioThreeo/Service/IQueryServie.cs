namespace DesafioThreeo.Service
{
    public interface IQueryService
    {
        Task<string> QueryAsync(string question);
    }
}
