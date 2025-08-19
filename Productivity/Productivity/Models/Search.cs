using System;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Productivity.Models
{
    public class Search
    {
        public string PartisipantName { get; set; }
        public int? IdCategory { get; set; }
        public string Hospital { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class MonitoringSearch
    {
        public string EmployeeName { get; set; }
        public string PolicyInfo { get; set; }
        public string Hospital { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class ReportSearch
    {
        public string Username { get; set;}
        [Required]
        public int Month { get; set; }
        [Required]
        public int Year { get; set; }
    }
}
