using System.Net;
using System.Net.Sockets;

namespace pcsm2.Helpers
{
    public static class IpAddressHelper
    {
        public static string GetAddressType(string host)
        {
            if (IPAddress.TryParse(host, out IPAddress ip))
            {
                if (IPAddress.IsLoopback(ip))
                {
                    return "Loopback (локальный)";
                }
                else if (ip.AddressFamily == AddressFamily.InterNetwork || 
                         ip.AddressFamily == AddressFamily.InterNetworkV6)
                {
                    if (IsPrivateIp(ip))
                    {
                        return "Локальный (частный)";
                    }
                    else
                    {
                        return "Публичный";
                    }
                }
                else
                {
                    return "Неизвестный тип";
                }
            }
            else
            {
                return "Доменное имя";
            }
        }

        public static bool IsPrivateIp(IPAddress ip)
        {
            byte[] bytes = ip.GetAddressBytes();
            if (bytes[0] == 10) return true;
            if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) return true;
            if (bytes[0] == 192 && bytes[1] == 168) return true;
            return false;
        }
    }
}