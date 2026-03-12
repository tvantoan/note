using FirebaseAdmin.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Note.Models;
using Note.Services;
namespace Note.Controllers
{
    [ApiController]
    [Route("api/user")]

    public class UserController(FirestoreService firestore,
    FirebaseAuthService auth) : ControllerBase

    {
        private readonly FirestoreService _firestore = firestore;
        private readonly FirebaseAuthService _auth = auth;

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var authHeader = Request.Headers.Authorization.ToString();

            if (string.IsNullOrEmpty(authHeader))
                return Unauthorized();

            var token = authHeader.Replace("Bearer ", "");
            var uid = await _auth.VerifyToken(token);

            if (uid == null)
                return Unauthorized();

            var profile = await _firestore.GetProfile(uid);
            return Ok(profile);
        }

        [HttpPut("edit")]
        public async Task<IActionResult> UpdateProfile([FromBody] UserModel user)
        {
            var authHeader = Request.Headers.Authorization.ToString();

            if (string.IsNullOrEmpty(authHeader))
                return Unauthorized();

            var token = authHeader.Replace("Bearer ", "");
            var uid = await _auth.VerifyToken(token);

            if (uid == null)
                return Unauthorized();

            await _firestore.UpdateProfile(uid, user);
            return Ok();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserModel user)
        {
            try
            {
                Console.WriteLine($"Đang tạo user với UID: '{user.UserId}'");
                await _firestore.AddUser(user);
                return Ok(new
                {
                    message = "User created successfully"
                });
            }
            catch (Exception ex)
            {

                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteUser()
        {
            try
            {
                var authHeader = Request.Headers.Authorization.ToString();

                if (string.IsNullOrEmpty(authHeader))
                    return Unauthorized();

                var token = authHeader.Replace("Bearer ", "");
                var uid = await _auth.VerifyToken(token);

                if (uid == null)
                    return Unauthorized();

                await FirebaseAuth.DefaultInstance.DeleteUserAsync(uid);

                await _firestore.DeleteUser(uid);
                return Ok(new
                {
                    message = "User deleted successfully"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred while deleting user: {ex.Message}");
                return StatusCode(500, new { error = "An error occurred while deleting the user." });
            }
        }
    }
}