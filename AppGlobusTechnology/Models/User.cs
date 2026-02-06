using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace AppGlobusTechnology.Models
{
    public class User
    {
        public int IdUser { get; set; }
        public string? Role { get; set; }
        public string? FullName { get; set; }
        public string? Login { get; set; }
        public string? Password { get; set; }
    }
}
