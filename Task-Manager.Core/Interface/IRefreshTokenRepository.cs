using Task_Manager.Core.Model;

namespace Task_Manager.Core.Interface
{
    public interface IRefreshTokenRepository
    {
        Task SaveRefreshTokenAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
        Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
        Task<bool> RotateRefreshTokenAsync(Guid currentTokenId, RefreshToken replacement, DateTime nowUtc, CancellationToken cancellationToken = default);
        Task<bool> RevokeRefreshTokenAsync(string tokenHash, DateTime nowUtc, CancellationToken cancellationToken = default);
    }
}
