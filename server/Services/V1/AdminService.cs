using server.DTOs.V1;
using server.DTOs.V1.Admin.Login;
using server.Helpers;
using server.Repositories.Interfaces.V1;
using server.Repositories.V1;

namespace server.Services.V1
{
    public class AdminService
    {
        private readonly IAdminRepository _repository;

        public AdminService(IAdminRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResponse<AdminLoginResponse>> LoginAsync(AdminLoginRequest request)
        {
            var admin = await _repository.GetByEmailAsync(request.Email);
            if (admin == null)
            {
                return new ApiResponse<AdminLoginResponse>
                {
                    Success = false,
                    StatusCode = 401,
                    Data = null
                };
            }

            // validate password
            bool isValidPassword = PasswordHelpers.VerifyPassword(request.Password, admin.PasswordHash);
            if (!isValidPassword)
            {
                return new ApiResponse<AdminLoginResponse>
                {
                    Success = false,
                    StatusCode = 401,
                    Data = null
                };
            }

            // generate token

            var response = new AdminLoginResponse
            {
                Name = admin.Name,
                Email = admin.Email,
                Role = admin.Role.ToString(),
                Token = "dummy-token" 
            };

            return new ApiResponse<AdminLoginResponse>
            {
                Success = true,
                StatusCode = 200,
                Data = response
            };
        }
    }
}