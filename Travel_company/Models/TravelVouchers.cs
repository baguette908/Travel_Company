using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Travel_company.Models;
namespace Travel_company.Models
{
   
    public class TravelVouchers
    {
        public int Id { get; set; }
        public int DestinationId { get; set; }  
        public decimal Price { get; set; }      
        public DateTime DepartureDate { get; set; } 
        public int DurationDays { get; set; }   
        public string Description { get; set; }

        
        public Destinations Destination { get; set; }
    }
}
