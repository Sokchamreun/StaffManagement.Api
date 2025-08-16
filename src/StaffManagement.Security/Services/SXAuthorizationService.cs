using StaffManagement.Security.ViewModels.Tokens;

namespace StaffManagement.Security.Services;

public interface ISXAuthorizationService
{
    Task<SXExchangeTokenModel> ExchangeTokenAsync();
    Task<SXLogoutResultModel> LogoutAsync();
}

public class SXAuthorizationService : ISXAuthorizationService
{
    public Task<SXExchangeTokenModel> ExchangeTokenAsync()
    {
        throw new NotImplementedException();
    }

    public Task<SXLogoutResultModel> LogoutAsync()
    {
        throw new NotImplementedException();
    }
}
