using NewApiProject.DTOs;
using NewApiProject.Models;
using NewApiProject.Repositories;

namespace NewApiProject.Services
{
    /// <summary>
    /// User service implementation containing business logic
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        public async Task<ApiResponse<IEnumerable<UserResponseDto>>> GetAllUsersAsync()
        {
            try
            {
                var users = await _userRepository.GetAllAsync();
                var userDtos = users.Select(MapToResponseDto);

                return new ApiResponse<IEnumerable<UserResponseDto>>
                {
                    Success = true,
                    Data = userDtos,
                    Message = "Users retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<UserResponseDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving users",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<UserResponseDto>> GetUserByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new ApiResponse<UserResponseDto>
                    {
                        Success = false,
                        Message = "Invalid user ID",
                        Errors = new[] { "User ID must be greater than 0" }
                    };
                }

                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return new ApiResponse<UserResponseDto>
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                return new ApiResponse<UserResponseDto>
                {
                    Success = true,
                    Data = MapToResponseDto(user),
                    Message = "User retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserResponseDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the user",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<UserResponseDto>> GetUserByEmailAsync(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return new ApiResponse<UserResponseDto>
                    {
                        Success = false,
                        Message = "Email is required"
                    };
                }

                var user = await _userRepository.GetByEmailAsync(email);
                if (user == null)
                {
                    return new ApiResponse<UserResponseDto>
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                return new ApiResponse<UserResponseDto>
                {
                    Success = true,
                    Data = MapToResponseDto(user),
                    Message = "User retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserResponseDto>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the user",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<UserResponseDto>> CreateUserAsync(CreateUserDto createUserDto)
        {
            try
            {
                if (createUserDto == null)
                {
                    return new ApiResponse<UserResponseDto>
                    {
                        Success = false,
                        Message = "User data is required"
                    };
                }

                // Check if email already exists
                var emailExists = await _userRepository.EmailExistsAsync(createUserDto.Email);
                if (emailExists)
                {
                    return new ApiResponse<UserResponseDto>
                    {
                        Success = false,
                        Message = "A user with this email already exists"
                    };
                }

                var user = new User
                {
                    FirstName = createUserDto.FirstName,
                    LastName = createUserDto.LastName,
                    Email = createUserDto.Email,
                    IsActive = true
                };

                var createdUser = await _userRepository.AddAsync(user);

                return new ApiResponse<UserResponseDto>
                {
                    Success = true,
                    Data = MapToResponseDto(createdUser),
                    Message = "User created successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserResponseDto>
                {
                    Success = false,
                    Message = "An error occurred while creating the user",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<UserResponseDto>> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            try
            {
                if (id <= 0)
                {
                    return new ApiResponse<UserResponseDto>
                    {
                        Success = false,
                        Message = "Invalid user ID"
                    };
                }

                if (updateUserDto == null)
                {
                    return new ApiResponse<UserResponseDto>
                    {
                        Success = false,
                        Message = "User data is required"
                    };
                }

                var existingUser = await _userRepository.GetByIdAsync(id);
                if (existingUser == null)
                {
                    return new ApiResponse<UserResponseDto>
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                // Check if email is being changed and if new email already exists
                if (existingUser.Email != updateUserDto.Email)
                {
                    var emailExists = await _userRepository.EmailExistsAsync(updateUserDto.Email);
                    if (emailExists)
                    {
                        return new ApiResponse<UserResponseDto>
                        {
                            Success = false,
                            Message = "A user with this email already exists"
                        };
                    }
                }

                // Update properties
                existingUser.FirstName = updateUserDto.FirstName;
                existingUser.LastName = updateUserDto.LastName;
                existingUser.Email = updateUserDto.Email;
                existingUser.IsActive = updateUserDto.IsActive;

                var updatedUser = await _userRepository.UpdateAsync(existingUser);

                return new ApiResponse<UserResponseDto>
                {
                    Success = true,
                    Data = MapToResponseDto(updatedUser),
                    Message = "User updated successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<UserResponseDto>
                {
                    Success = false,
                    Message = "An error occurred while updating the user",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<bool>> DeleteUserAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Invalid user ID"
                    };
                }

                var exists = await _userRepository.ExistsAsync(id);
                if (!exists)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "User not found"
                    };
                }

                await _userRepository.DeleteAsync(id);

                return new ApiResponse<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "User deleted successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while deleting the user",
                    Errors = new[] { ex.Message }
                };
            }
        }

        public async Task<ApiResponse<IEnumerable<UserResponseDto>>> GetActiveUsersAsync()
        {
            try
            {
                var users = await _userRepository.GetActiveUsersAsync();
                var userDtos = users.Select(MapToResponseDto);

                return new ApiResponse<IEnumerable<UserResponseDto>>
                {
                    Success = true,
                    Data = userDtos,
                    Message = "Active users retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<UserResponseDto>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving active users",
                    Errors = new[] { ex.Message }
                };
            }
        }

        private static UserResponseDto MapToResponseDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt ?? user.CreatedAt
            };
        }
    }
}
