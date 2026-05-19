using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MobileProvider_BillingSystem.Models
{
    public class Tariff
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal MonthlyPrice { get; set; }
        public int MinutesPackage { get; set; }
        public int GigabytesPackage { get; set; }
        public int SmsPackage { get; set; }
        public bool IsArchived { get; set; }
    }
}
