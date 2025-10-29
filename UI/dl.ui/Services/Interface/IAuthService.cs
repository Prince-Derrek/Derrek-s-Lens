using dl.ui.ViewModels;

namespace dl.ui.Services.Interface
{
    public interface IAuthService
    {
        Task<LoginResponseViewModel?> LoginAsync(LoginViewModel model);
    }
}
