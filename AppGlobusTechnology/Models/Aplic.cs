using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace AppGlobusTechnology.Models
{
    public class Aplic
    {
        public int IdAplic { get; set; }
        public int IdServ { get; set; } 
        public int IdClient { get; set; }
        public DateTime DateAplic { get; set; }
        public string Status { get; set; } = string.Empty;
        public int CountPeople{ get; set; }
        public decimal TotalPrice { get; set; }
        public string  Comment { get; set; } = string.Empty;
        
    }
}
