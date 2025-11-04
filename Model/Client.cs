using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PestControl.Model
{
    public class Client
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ClientAdress { get; set; } = string.Empty;
        public string ClientPhone { get; set; } = string.Empty;
        public DateTime ModDate { get; set; }

    }
}
