using System;

namespace pcsm2.Models
{
    public class UrlHistoryItem
    {
        public string Url { get; set; }
        public DateTime Timestamp { get; set; }
        
        public override string ToString()
        {
            return $"{Timestamp:HH:mm:ss} - {Url}";
        }
    }
}