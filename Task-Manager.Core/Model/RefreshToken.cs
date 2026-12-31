namespace Task_Manager.Core.Model
{
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public int UserId { get; set; }
        public DateTime ExpiresOnUtc { get; set; }
        public DateTime? RevokedOnUtc { get; set; }
    }
}
