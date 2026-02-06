using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace AppGlobusTechnology.Models
{
    public class Service
    {
        public int IdService { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public int Duration { get; set; }
        public DateTime StartDate { get; set; }
        public decimal Price { get; set; }
        public string CommType { get; set; } = string.Empty;
        public int TeamCapacity { get; set; }
        public int FreeSlots{ get; set; }
        public string? PhotoFileName { get; set; }
        public string PhotoPath
        {
            get
            {
                if (!string.IsNullOrEmpty(PhotoFileName))
                {
                    return $"/Images/{PhotoFileName}";
                }
                return "/Images/default_tour.png";
            }
        }
    }
}
