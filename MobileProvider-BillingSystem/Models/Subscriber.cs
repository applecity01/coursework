using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MobileProvider_BillingSystem.Models
{
    public class Subscriber
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int UserId { get; set; }
        public User UserAccount { get; set; }
        public List<SimCard>  SimCards { get; set; } = new List<SimCard>();
    }
}
