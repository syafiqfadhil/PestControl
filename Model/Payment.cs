using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PestControl.Model
{
    public class Payment
    {
        public int Id { get; set; }
        public int PaymentId { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; } 
        public int PackageId { get; set; }
        public Package Package { get; set; }
        public string TransactionCode { get; set; } = string.Empty;
        public double Price { get; set; }
        public int Amount { get; set; }
        public double Total { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
    }
}
