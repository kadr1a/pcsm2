using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using pcsm2.Models;

namespace pcsm2.Services
{
    public class NetworkInterfaceService
    {
        public List<NetworkInterfaceInfo> GetAllInterfaces()
        {
            var interfaces = new List<NetworkInterfaceInfo>();
            
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                var info = new NetworkInterfaceInfo();
                info.Name = ni.Name;
                info.Description = ni.Description;
                info.InterfaceType = ni.NetworkInterfaceType.ToString();
                info.OperationalStatus = ni.OperationalStatus.ToString();
                info.Speed = ni.Speed > 0 ? (ni.Speed / 1000000) + " Мбит/с" : "Недоступно";
                info.MacAddress = BitConverter.ToString(ni.GetPhysicalAddress().GetAddressBytes());

                var ipProps = ni.GetIPProperties();
                foreach (var ip in ipProps.UnicastAddresses)
                {
                    if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        info.IpAddress = ip.Address.ToString();
                        info.SubnetMask = ip.IPv4Mask?.ToString();
                        break;
                    }
                }

                interfaces.Add(info);
            }
            
            return interfaces;
        }
    }
}