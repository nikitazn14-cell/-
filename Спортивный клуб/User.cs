using System;
using System.Collections.Generic;
using System.Text;

namespace Спортивный_клуб
{
    public class User
    {
        public int ID { get; set; }
        public string FIO { get; set; }
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; }
        public DateTime SubscriptionStart { get; set; }
        public DateTime SubscriptionEnd { get; set; }
    }
}
