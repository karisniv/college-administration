using CollegeAdministrationAPI.DTO.Auth;

namespace CollegeAdministrationAPI.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResponseDTO> RegisterAsync(RegisterRequestDTO request);
        Task<AuthResponseDTO> LoginAsync(LoginRequestDTO request);
    }
}