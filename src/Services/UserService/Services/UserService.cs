using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.Models;
using UserService.Messaging;

namespace UserService.Services;

public class UserService : IUserService
{
    private readonly UserDbContext _context;
    private readonly IMessagePublisher _messagePublisher;

    public UserService(UserDbContext context, IMessagePublisher messagePublisher)
    {
        _context = context;
        _messagePublisher = messagePublisher;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Publicar evento de usuário criado
        await _messagePublisher.PublishAsync("user.created", new
        {
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        });

        return user;
    }

    public async Task<bool> UpdateUserAsync(int id, User user)
    {
        var existingUser = await _context.Users.FindAsync(id);
        if (existingUser == null)
            return false;

        existingUser.Name = user.Name;
        existingUser.Email = user.Email;
        
        await _context.SaveChangesAsync();

        // Publicar evento de usuário atualizado
        await _messagePublisher.PublishAsync("user.updated", new
        {
            UserId = existingUser.Id,
            Name = existingUser.Name,
            Email = existingUser.Email
        });

        return true;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        // Publicar evento de usuário deletado
        await _messagePublisher.PublishAsync("user.deleted", new
        {
            UserId = id
        });

        return true;
    }
}

