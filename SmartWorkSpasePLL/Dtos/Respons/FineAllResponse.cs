namespace SmartWorkSpasePLL.Dtos.Respons
{
    public class FineAllResponse
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string userFullName { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public bool BlocksCheckIn { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? Method { get; set; }

        public DateTime IssuedAt { get; set; }

        public DateTime? DueDate { get; set; }

        public bool PaidAt { get; set; }
    }
}