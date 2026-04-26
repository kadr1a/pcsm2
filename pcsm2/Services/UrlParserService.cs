using System;
using pcsm2.Helpers;

namespace pcsm2.Services
{
    public class UrlParserService
    {
        public Uri ParseUrl(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("URL не может быть пустым");
                
            if (!input.StartsWith("http://") && !input.StartsWith("https://"))
            {
                input = "http://" + input;
            }
            
            return new Uri(input);
        }
        
        public string GetAddressType(string host)
        {
            return IpAddressHelper.GetAddressType(host);
        }
    }
}