using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Task_Manager.Core.Interface;
using Task_Manager.Core.Model;
using Task_Manager.Infrastructure.Data;

namespace Task_Manager.Infrastructure.Services
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _context;

        public RefreshTokenRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task SaveRefreshTokenAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
        {
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default)
        {
            return _context.RefreshTokens
                .SingleOrDefaultAsync(refreshToken => refreshToken.Token == token, cancellationToken);
        }

        public async Task<bool> RotateRefreshTokenAsync(
            Guid currentTokenId,
            RefreshToken replacement,
            DateTime nowUtc,
            CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var affectedRows = await _context.RefreshTokens
                .Where(refreshToken => refreshToken.Id == currentTokenId
                    && refreshToken.RevokedOnUtc == null
                    && refreshToken.ExpiresOnUtc > nowUtc)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(refreshToken => refreshToken.RevokedOnUtc, nowUtc),
                    cancellationToken);

            if (affectedRows == 0)
            {
                return false;
            }

            _context.RefreshTokens.Add(replacement);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return true;
        }

        public async Task<bool> RevokeRefreshTokenAsync(
            string tokenHash,
            DateTime nowUtc,
            CancellationToken cancellationToken = default)
        {
            var affectedRows = await _context.RefreshTokens
                .Where(refreshToken => refreshToken.Token == tokenHash
                    && refreshToken.RevokedOnUtc == null)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(refreshToken => refreshToken.RevokedOnUtc, nowUtc),
                    cancellationToken);

            return affectedRows > 0;
        }
    }
}
