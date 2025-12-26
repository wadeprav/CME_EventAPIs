using CME.Interface;
using CME.Model;
using CME.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eyematters_dotnetcore_backend_apis_mongo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userRepository;

        public UserController(IUserService userRepository)
        {
            _userRepository = userRepository;
        }
        //[Authorize]
        [HttpGet("GetAllUsers")]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            var users = await _userRepository.GetAll();
            return Ok(users);
        }
        [HttpGet("{id:length(24)}", Name = "GetUserById")]
        public async Task<ActionResult<User>> GetById(string id)
        {
            var user = await _userRepository.GetById(id);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }
        [HttpGet("{id:length(24)}", Name = "GetUserById")]
        public async Task<ActionResult<User>> GetByEmailId(string EmailId)
        {
            var user = await _userRepository.GetById(EmailId);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        //[Authorize]
        [HttpPost("/user/signup")]
        public async Task<IActionResult> Create(User user)
        {
            await _userRepository.Create(user);
            EmailSender.SendEmail("User registration successful", "User registration successful.");

            return CreatedAtRoute("GetUserById", new { id = user.Id }, user);
        }

        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, User userIn)
        {
            try
            {
                var existingUser = await _userRepository.GetById(id);

                if (existingUser == null)
                {
                    return NotFound(new { message = "User not found." });
                }

                userIn.Id = existingUser.Id;

                await _userRepository.Update(userIn);

                return Ok(new { message = "User updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while updating the user.",
                    error = ex.Message
                });
            }
        }

        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userRepository.GetById(id);

            if (user == null)
            {
                return NotFound();
            }

            await _userRepository.Delete(user.Id);
            EmailSender.SendEmail($"User {user.Id} delete successful", "User deleted successfully.");

            return NoContent();
        }
        
    }
}