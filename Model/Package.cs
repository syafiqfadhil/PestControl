using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PestControl.Model
{
    public class Package
    {
        public int Id { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; } = string.Empty;
        public string PackageDescription { get; set; } = string.Empty;
        public double PackagePrice { get; set; }
        public DateTime ModDate { get; set; }
    }
}
