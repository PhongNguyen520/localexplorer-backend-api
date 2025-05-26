using System;

namespace LocalExplorer.Services.DTOs.PayOSDTO
{
    public class PayOSTransaction
    {
        public int Id { get; set; }
        public string OrderCode { get; set; }
        public double Amount { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
} 