using Microsoft.AspNetCore.Mvc;
using maccleaning_app.Data;
using maccleaning_app.DTOs;
using maccleaning_app.Models;

namespace maccleaning_app.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UsersController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers()
    {
        var users = await _userRepository.GetAllAsync();
        var userDtos = users.Select(u => new UserResponseDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            CreatedAt = u.CreatedAt,
            UpdatedAt = u.UpdatedAt
        });
        return Ok(userDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseDto>> GetUserById(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
            return NotFound(new { message = "User not found" });

        var userDto = new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
        return Ok(userDto);
    }

    [HttpPost]
    public async Task<ActionResult<UserResponseDto>> CreateUser(CreateUserDto createUserDto)
    {
        if (string.IsNullOrEmpty(createUserDto.Email))
            return BadRequest(new { message = "Email is required" });

        var existingUser = await _userRepository.GetByEmailAsync(createUserDto.Email);
        if (existingUser != null)
            return Conflict(new { message = "Email already exists" });

        var user = new User
        {
            Name = createUserDto.Name,
            Email = createUserDto.Email,
            PasswordHash = createUserDto.Password // In production, hash this password
        };

        var createdUser = await _userRepository.CreateAsync(user);
        var responseDto = new UserResponseDto
        {
            Id = createdUser.Id,
            Name = createdUser.Name,
            Email = createdUser.Email,
            CreatedAt = createdUser.CreatedAt,
            UpdatedAt = createdUser.UpdatedAt
        };

        return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, responseDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UserResponseDto>> UpdateUser(int id, UpdateUserDto updateUserDto)
    {
        var existingUser = await _userRepository.GetByIdAsync(id);
        if (existingUser == null)
            return NotFound(new { message = "User not found" });

        if (!string.IsNullOrEmpty(updateUserDto.Email))
        {
            var emailExists = await _userRepository.GetByEmailAsync(updateUserDto.Email);
            if (emailExists != null && emailExists.Id != id)
                return Conflict(new { message = "Email already exists" });
        }

        existingUser.Name = updateUserDto.Name ?? existingUser.Name;
        existingUser.Email = updateUserDto.Email ?? existingUser.Email;
        if (!string.IsNullOrEmpty(updateUserDto.Password))
            existingUser.PasswordHash = updateUserDto.Password;

        var updatedUser = await _userRepository.UpdateAsync(id, existingUser);
        var responseDto = new UserResponseDto
        {
            Id = updatedUser!.Id,
            Name = updatedUser.Name,
            Email = updatedUser.Email,
            CreatedAt = updatedUser.CreatedAt,
            UpdatedAt = updatedUser.UpdatedAt
        };

        return Ok(responseDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var deleted = await _userRepository.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = "User not found" });

        return NoContent();
    }
}
