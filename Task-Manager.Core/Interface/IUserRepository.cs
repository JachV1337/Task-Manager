using Task_Manager.Core.Model;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(
        string email,
        CancellationToken token);

    Task AddAsync(
        User user,
        CancellationToken token);
}