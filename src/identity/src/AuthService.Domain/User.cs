using System;

namespace AuthService.Domain;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string User = "User";
}

public class User
{
    public Guid Id { get; private set; }
    public string Username { get; private set; }
    public string PasswordHash { get; private set; }
    public string Role { get; private set; }

    // CORREÇÃO: Alterado de 'private set' para 'set'
    public int Credits { get; set; }

    public DateTime CreatedAt { get; private set; }

    protected User() { }

    public User(string username, string passwordHash, string role)
    {
        Id = Guid.NewGuid();
        Username = username;
        PasswordHash = passwordHash;
        Role = role;
        Credits = 0;
        CreatedAt = DateTime.UtcNow;
    }

    // O método AddCredits agora é desnecessário, mas podemos mantê-lo por semântica.
    public void AddCredits(int amount)
    {
        if (amount < 0) throw new ArgumentException("A quantidade de créditos a adicionar não pode ser negativa.", nameof(amount));
        Credits += amount;
    }

    public void DeductCredits(int amount)
    {
        if (amount < 0) throw new ArgumentException("A quantidade de créditos a deduzir não pode ser negativa.", nameof(amount));
        if (Credits < amount) throw new InvalidOperationException("Créditos insuficientes.");
        Credits -= amount;
    }

    public void UpdatePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
    }

    public void UpdateRole(string newRole)
    {
        if (newRole == UserRoles.Admin || newRole == UserRoles.User)
        {
            Role = newRole;
        }
    }
}