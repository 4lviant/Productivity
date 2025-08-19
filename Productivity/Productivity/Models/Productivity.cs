using System;
using System.Data;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Productivity.Models
{
    public class ProductivityViewModel
    {
        public int ID { get; set; }        
        [Required]
        public string Asurance { get; set; }
        [Required]
        public string CardNo { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Hospital { get; set; }
        [Required]
        public DateTime? AdmissionDate { get; set; }
        [Required]
        public DateTime? MedicalInformationReceivedDate { get; set; }
        
        public DateTime? IssueDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string UpdateBy { get; set; }
        [Required]
        public string NIK { get; set; }
        public string IssueRangeTime { get; set; }
        public string SLA { get; set; }
        [Required]
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class SearchCardNo
    {
        public int ID { get; set; }
        public string Asurance { get; set; }
        public string CardNo { get; set; }
        public string Name { get; set; }
        
    }
}
