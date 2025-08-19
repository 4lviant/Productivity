using System;
using System.Data;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Productivity.Models
{
    public class MonitoringViewModel
    {
        public int ID { get; set; }
        [Required]
        public string NIK { get; set; }
        [Required]
        public int? CaseID { get; set; }
        [Required]
        public string PolicyNo { get; set; }
        [Required]
        public string MemberNo { get; set; }
        [Required]
        public string MemberName { get; set; }
        [Required]
        public int? ProviderID { get; set; }
        [Required]
        public string ProviderName { get; set; }
        [Required]
        public int? PolicyInformationID { get; set; }
        [Required]
        public string PolicyInformation { get; set; }
        [Required]
        public int? MedicalServiceID { get; set; }
        public string MedicalServiceCode { get; set; }
        [Required]
        public string MedicalServiceName { get; set; }
        public string MedicalServiceGroup { get; set; }
        public int? PlanID { get; set; }
        public string PlanCode { get; set; }
        public string PlanName { get; set; }
        public string Remark { get; set; }
        [Required]
        public int? StatusID { get; set; }
        [Required]
        public string StatusName { get; set; }
        [Required]
        public DateTime? AdmissionDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string UpdateBy { get; set; }
       
    }

    public class SearchCases
    {
        public int ID { get; set; }
        public string PolicyNo { get; set; }
        public string MemberNo { get; set; }
        public string MemberName { get; set; }
        public int ProviderID { get; set; }
        public string ProviderName { get; set; }
        public int PolicyInformationID { get; set; }
        public string PolicyInformation { get; set; }
        public int MedicalServiceID { get; set; }
        public string MedicalServiceName { get; set; }
        public int StatusID { get; set; }
        public string StatusName { get; set; }
        public DateTime? AdmissionDate { get; set; }
    }
}
