using NewApiProject.DTOs;

namespace NewApiProject.Services
{
    /// <summary>
    /// User service interface defining business operations
    /// </summary>
    public interface IUserService
    {
        Task<ApiResponse<IEnumerable<UserResponseDto>>> GetAllUsersAsync();
        Task<ApiResponse<UserResponseDto>> GetUserByIdAsync(int id);
        Task<ApiResponse<UserResponseDto>> GetUserByEmailAsync(string email);
        Task<ApiResponse<UserResponseDto>> CreateUserAsync(CreateUserDto createUserDto);
        Task<ApiResponse<UserResponseDto>> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
        Task<ApiResponse<bool>> DeleteUserAsync(int id);
        Task<ApiResponse<IEnumerable<UserResponseDto>>> GetActiveUsersAsync();
    }
}
