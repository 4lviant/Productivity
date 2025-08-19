using System;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace Productivity.Models
{
    public class Login
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
