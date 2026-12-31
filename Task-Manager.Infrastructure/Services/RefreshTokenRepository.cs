using System;
using System.Collections.Generic;
using System.Text;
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
        public async Task SaveRefreshToken(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();
        }
    }
}
