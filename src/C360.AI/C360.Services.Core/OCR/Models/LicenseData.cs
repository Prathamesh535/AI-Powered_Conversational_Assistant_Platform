using System;

namespace C360.Services.Core.OCR.Models
{
    public class LicenseData
    {
        public string? DriverName { get; set; }

        public string? AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        public string? AddressLine3 { get; set; }

        public DateTime? IssueDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public TransactionType Transaction { get; set; }

        public Sex Sex { get; set; }

        public DateTime? DateOfPayment { get; set; }

        public string? PermitNumber { get; set; }

        public string? PermitNumberSuffix { get; set; }

        public int Class { get; set; }
    }
}
