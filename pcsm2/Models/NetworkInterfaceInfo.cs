using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace pcsm2.Models
{
    public class NetworkInterfaceInfo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string IpAddress { get; set; }
        public string SubnetMask { get; set; }
        public string MacAddress { get; set; }
        public string OperationalStatus { get; set; }
        public string Speed { get; set; }
        public string InterfaceType { get; set; }
    }
}