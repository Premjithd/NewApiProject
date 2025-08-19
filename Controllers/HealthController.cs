using Microsoft.AspNetCore.Mvc;
using NewApiProject.DTOs;

namespace NewApiProject.Controllers
{
    /// <summary>
    /// Health check and system status endpoints
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class HealthController : ControllerBase
    {
        /// <summary>
        /// Basic health check endpoint
        /// </summary>
        /// <returns>API health status</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        public ActionResult<ApiResponse<object>> GetHealth()
        {
            var healthInfo = new
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Version = "1.0.0",
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown"
            };

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = healthInfo,
                Message = "API is running successfully"
            });
        }

        /// <summary>
        /// Detailed health check with system information
        /// </summary>
        /// <returns>Detailed system health status</returns>
        [HttpGet("detailed")]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        public ActionResult<ApiResponse<object>> GetDetailedHealth()
        {
            var detailedInfo = new
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Version = "1.0.0",
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown",
                MachineName = Environment.MachineName,
                ProcessorCount = Environment.ProcessorCount,
                WorkingSet = Environment.WorkingSet,
                OSVersion = Environment.OSVersion.ToString(),
                RuntimeVersion = Environment.Version.ToString()
            };

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Data = detailedInfo,
                Message = "API is running successfully with detailed system information"
            });
        }
    }
}
