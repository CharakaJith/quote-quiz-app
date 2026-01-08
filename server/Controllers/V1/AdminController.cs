using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using server.DTOs.V1;
using server.DTOs.V1.Admin.Login;
using server.Helpers;
using server.Services.V1;

namespace server.Controllers.V1
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly ILogger<AdminController> _logger;
        private readonly AdminService _adminService;

        public AdminController(ILogger<AdminController> logger, AdminService adminService)
        {
            _logger = logger;
            _adminService = adminService;
        }

        // POST: /api/v1/admin
        [HttpPost]
        public async Task<IActionResult> AdminLogin([FromBody] AdminLoginRequest request)
        {
            try
            {
                var result = await _adminService.LoginAsync(request);
                if (!result.Success)
                {
                    return Unauthorized(new ApiResponse<object>
                    {
                        Success = false,
                        StatusCode = 401,
                        Data = new
                        {
                            Message = Responses.InvalidCredentials
                        }
                    });
                }

                return Ok(new ApiResponse<AdminLoginResponse>
                {
                    Success = true,
                    StatusCode = 200,
                    Data = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "admin login failed: {email}", request.Email);

                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    StatusCode = 500,
                    Data = new
                    {
                        Message = Messages.ServerError
                    }
                });
            }
        }
    }
}