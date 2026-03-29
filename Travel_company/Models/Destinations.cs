using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Travel_company.Models
{
    public class Destinations
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public float Price { get; set; }

        public List <TravelVouchers> TravelVouchers { get; set; }
    }
}
