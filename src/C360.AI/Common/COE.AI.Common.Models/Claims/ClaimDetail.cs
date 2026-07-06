using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace COE.AI.Common.Models.Claims
{
    public class ClaimDetail
    {
        public ClaimDetail()
        {
            this.Remarks = new List<string>();
        }

        public string Procedure { get; set; }

        public decimal SubmittedAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal DeductibleAmount { get; set; }

        public decimal CoinsuranceAmount { get; set; }

        public decimal CopayAmount { get; set; }

        public DateTime FromServiceDate { get; set; }

        public DateTime ToServiceDate { get; set; }

        public DateTime ReceivedDate { get; set; }

        public string Provider { get; set; }

        public string Status { get; set; }

        public DateTime CreatedDate { get; set; }

        public string ProductName { get; set; }

        public decimal Charge { get; set; }

        public string Diagnosis { get; set; }

        public List<string> Remarks { get; set; }

        public string Payee { get; set; }

        [JsonProperty("ineligible_amount")]
        public decimal IneligibleAmount { get; set; }

        [JsonProperty("patient_responsibility")]
        public decimal PatientResponsibility { get; set; }

        public string ClaimProcedureStatus { get; set; }

        public string Currency { get; set; }

        public long ProcedureId { get; set; }

        public string Country { get; set; }
    }
}
