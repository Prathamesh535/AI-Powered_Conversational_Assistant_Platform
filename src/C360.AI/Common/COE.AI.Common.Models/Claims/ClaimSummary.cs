using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace COE.AI.Common.Models.Claims
{
    public class ClaimSummary
    {
        public ClaimSummary()
        {
            this.ClaimDetails = new List<ClaimDetail>();
        }

        [JsonProperty("_id")]
        public string Id { get; set; }

        [JsonProperty("lob")]
        public string LOB { get; set; }

        public string Coverage { get; set; }

        public string PolicyNo { get; set; }

        public long Patient { get; set; }

        public string MasterId { get; set; }

        public string Name { get; set; }

        public string Type { get; set; }

        public DateTime CreatedDate { get; set; }

        public string ProductContractName { get; set; }

        public string ProductName { get; set; }

        public string Status { get; set; }

        public string Currency { get; set; }

        public DateTime FromServiceDate { get; set; }

        public List<ClaimDetail> ClaimDetails { get; set; }

        public decimal TotalCharge
        {
            get
            {
                return this.ClaimDetails.Sum(d => d.SubmittedAmount);
            }
        }

        public decimal TotalPatientResponsibility
        {
            get
            {
                return this.ClaimDetails.Sum(d => d.PatientResponsibility);
            }
        }

        public decimal TotalPaidAmount
        {
            get
            {
                return this.ClaimDetails.Sum(d => d.PaidAmount);
            }
        }

        public decimal TotalDeductibleAmount
        {
            get
            {
                return this.ClaimDetails.Sum(d => d.DeductibleAmount);
            }
        }

        public DateTime ReceivedDate
        {
            get
            {
                return this.ClaimDetails.FirstOrDefault().ReceivedDate;
            }
        }

        public string Provider
        {
            get
            {
                return this.ClaimDetails.FirstOrDefault()?.Provider ?? string.Empty;
            }
        }
    }
}
