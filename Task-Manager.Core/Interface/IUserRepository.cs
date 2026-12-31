using Task_Manager.Core.Model;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(
        string email);

    Task<User?> GetByIdAsync(int id);

    Task AddAsync(
        User user,
        CancellationToken token);
}
