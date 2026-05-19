using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MobileProvider_BillingSystem.Models
{
    public class SimCard
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; }
        public decimal Balance { get; set; }
        public float RemainingGigabytes { get; set; }
        public float RemainingMinutes { get; set; }

        public int SubscriberId { get; set; }
        public Subscriber Subscriber { get; set; }

        public int TarrifId { get; set; }
        public Tariff Tariff { get; set; }

    }
}
