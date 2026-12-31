using System;
using System.Collections.Generic;
using System.Text;
using Task_Manager.Core.Model;

namespace Task_Manager.Core.Interface
{
    public interface IRefreshTokenRepository
    {
        Task SaveRefreshToken(RefreshToken refreshToken);
    }
}
