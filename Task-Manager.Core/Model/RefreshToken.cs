using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Manager.Core.Model
{
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public string Token { get; set; }
        public int UserId { get; set; }
        public DateTime ExpiresOnUtc { get; set; }
        public User User { get; set; }
    }
}
