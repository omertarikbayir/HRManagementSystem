using System;

namespace HR.Core.Models
{
    public class Document
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string DocumentType { get; set; }
        public string FilePath { get; set; }
        public DateTime CreatedDate { get; set; }
        public string EBelgeStatus { get; set; }
    }
}