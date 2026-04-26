using System;

namespace ASpynix.Web.Models.Entities
{
    public class Feedback
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}