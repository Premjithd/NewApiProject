using Microsoft.AspNetCore.Mvc;
using NewApiProject.DTOs;
using NewApiProject.Services;

namespace NewApiProject.Controllers
{
    /// <summary>
    /// User management API endpoints
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        /// <summary>
        /// Get all users
        /// </summary>
        /// <returns>List of users</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserResponseDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserResponseDto>>>> GetAllUsers()
        {
            var result = await _userService.GetAllUsersAsync();
            return result.Success ? Ok(result) : StatusCode(500, result);
        }

        /// <summary>
        /// Get a specific user by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetUser(int id)
        {
            var result = await _userService.GetUserByIdAsync(id);
            
            if (!result.Success)
            {
                if (result.Message == "User not found")
                    return NotFound(result);
                if (result.Message == "Invalid user ID")
                    return BadRequest(result);
                return StatusCode(500, result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get a user by email address
        /// </summary>
        /// <param name="email">User email</param>
        /// <returns>User details</returns>
        [HttpGet("by-email/{email}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetUserByEmail(string email)
        {
            var result = await _userService.GetUserByEmailAsync(email);
            
            if (!result.Success)
            {
                if (result.Message == "User not found")
                    return NotFound(result);
                if (result.Message == "Email is required")
                    return BadRequest(result);
                return StatusCode(500, result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Create a new user
        /// </summary>
        /// <param name="createUserDto">User creation data</param>
        /// <returns>Created user</returns>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> CreateUser([FromBody] CreateUserDto createUserDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid input data",
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            var result = await _userService.CreateUserAsync(createUserDto);
            
            if (!result.Success)
            {
                if (result.Message == "User data is required" || result.Message == "A user with this email already exists")
                    return BadRequest(result);
                return StatusCode(500, result);
            }

            return CreatedAtAction(nameof(GetUser), new { id = result.Data!.Id }, result);
        }

        /// <summary>
        /// Update an existing user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="updateUserDto">User update data</param>
        /// <returns>Updated user</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<UserResponseDto>>> UpdateUser(int id, [FromBody] UpdateUserDto updateUserDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid input data",
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            var result = await _userService.UpdateUserAsync(id, updateUserDto);
            
            if (!result.Success)
            {
                if (result.Message == "User not found")
                    return NotFound(result);
                if (result.Message == "Invalid user ID" || result.Message == "User data is required" || 
                    result.Message == "A user with this email already exists")
                    return BadRequest(result);
                return StatusCode(500, result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Delete a user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>Deletion result</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteUser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            
            if (!result.Success)
            {
                if (result.Message == "User not found")
                    return NotFound(result);
                if (result.Message == "Invalid user ID")
                    return BadRequest(result);
                return StatusCode(500, result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get all active users
        /// </summary>
        /// <returns>List of active users</returns>
        [HttpGet("active")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserResponseDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 500)]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserResponseDto>>>> GetActiveUsers()
        {
            var result = await _userService.GetActiveUsersAsync();
            return result.Success ? Ok(result) : StatusCode(500, result);
        }
    }
}
