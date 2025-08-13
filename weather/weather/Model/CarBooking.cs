using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace weather.Model
{
    public class CarBooking
    {
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public int NumOfTravellers { get; set; }
        public int CarId { get; set; }
        public string UserEmail { get; set; }
    }
}
