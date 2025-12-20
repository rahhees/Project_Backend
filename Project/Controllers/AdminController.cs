using Application.DTOs.Admin;
using Application.Interfaces;
using Application.UseCases.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Project.WebAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly GetAllUserCase _getAllUsers;

        private readonly GetUserByIdUseCase _getUserById;

        private readonly DeleteUserCase _deleteUser;

        private readonly BlockUnblockUser _blockUnblockUser;

        public AdminController(GetAllUserCase getAllUsers,GetUserByIdUseCase getUserByIdUseCase,DeleteUserCase deleteUserCase,BlockUnblockUser blockUnblockUser)
        {
            _getAllUsers = getAllUsers;
            _getUserById = getUserByIdUseCase;
            _deleteUser = deleteUserCase;
            _blockUnblockUser = blockUnblockUser;
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var response = await _getAllUsers.ExecuteAsync();

            

            return Ok(ApiResponse<List<UserResponse>>.Success(response,"Users fetched successfully"));
        }

        [HttpGet("{id}")]

        public async Task <IActionResult> GetUserById(int id)
        {
            var response = await _getUserById.ExecuteAsync(id);

            if(response == null)
            {
                return NotFound(ApiResponse<string>.Fail("User not found"));
            }

            return Ok(ApiResponse<UserResponse>.Success( response,"User fetched successfully" ));
        }

        [HttpDelete("{id}")]

        public async Task <IActionResult> DeleteUser(int id)
        {
            var deleted = await _deleteUser.ExecuteAsync(id);

            if (!deleted)
            {
                return NotFound(ApiResponse<string>.Fail("User not found"));
            }

            return Ok(ApiResponse<string>.Success(null, "User deleted successfully"));
        }

        [HttpPut("{id}/block-status")] 
        public async Task<IActionResult> ToggleBlockStatus(int id)
        {
            var newStatus = await _blockUnblockUser.ExecuteAsync(id);

            if (newStatus == null)
            {
                return NotFound(ApiResponse<string>.Fail("User not found"));
            }

            string message = newStatus.Value ? "User has been blocked" : "User has been unblocked";

            return Ok(ApiResponse<bool>.Success(newStatus.Value, message));
        }
    }
    }

