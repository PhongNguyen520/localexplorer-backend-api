namespace LocalExplorer.Services.Interfaces
{
    public interface IUserContextService
    {
        Guid GetUserId();
        string GetUserEmail();
        string GetUserName();
        string GetUserRole();
    }
}
