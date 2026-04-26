using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace pcsm2.Services
{
    public class PingService
    {
        public async Task<string> PingHostAsync(string host)
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = await ping.SendPingAsync(host);
                    if (reply.Status == IPStatus.Success)
                    {
                        return $"Успешно, время: {reply.RoundtripTime} мс";
                    }
                    else
                    {
                        return $"Ошибка: {reply.Status}";
                    }
                }
            }
            catch (System.Exception ex)
            {
                return $"Ошибка: {ex.Message}";
            }
        }
    }
}