using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeManagerBasic.Models
{
    public class EmployeeEvent
    {
        public string Day { get; set; }
        public string Date { get; set; }
        public string From { get; set; }
        public string Till { get; set; }
        public double TotalHours { get; set; }
        public double TotalSoFar { get; set; }
        public string Comment { get; set; }
    }
}
