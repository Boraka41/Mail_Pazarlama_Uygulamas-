using Mail_Pazarlama_Uygulaması.Models;
using Mail_Pazarlama_Uygulaması.Services;
using Microsoft.AspNetCore.Mvc;
using Mail_Pazarlama_Uygulaması.Requests;

namespace Mail_Pazarlama_Uygulaması.Controllers
{
    [Route("user")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        // Kullanıcıyı ID'ye göre getir
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new { Message = $"User with ID {id} not found." });

            return Ok(user);
        }

        // Tüm kullanıcıları getir
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            if (users == null || users.Count == 0)
                return NotFound(new { Message = "No users found." });

            return Ok(users);
        }

        // Kullanıcıyı güncelle
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest updateUserRequest)
        {
            updateUserRequest.Id = id;

            var user = new Users
            {
                Id = id,
                FirstName = updateUserRequest.FirstName,
                LastName = updateUserRequest.LastName,
                Email = updateUserRequest.Email,
            };

            try
            {
                var updatedUser = await _userService.UpdateUserAsync(user, updateUserRequest.Password);
                return Ok(updatedUser);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // Kullanıcıyı sil
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                await _userService.DeleteUserAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }
    }
}
