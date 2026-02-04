using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class SecurityEvent
    {
        public int Id { get; set; }
        public string DeviceId { get; set; }
        public DateTime Timestamp { get; set; }
        public string Url { get; set; }
    }

    internal class SecurityEventToprocess : SecurityEvent
    {
        public bool IsValidForProcessing { get; set; }
    }

    internal class EnrichedSecurityEvent : SecurityEventToprocess
    {
        public string Category { get; set; }
        public string DeviceLocation { get; set; }
    }
}