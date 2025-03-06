using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MessagingStandards.SWIFT;

namespace MessagingStandards.Entities.SWIFT
{
    public class BasicHeader 
    {
        public string ApplicationID { get; set; }
        public string ServiceID { get; set; }
        public string SenderBIC { get; set; }
        public string SessionNumber { get; set; }
        public string SequenceNumber { get; set; }

        public BasicHeader() { }

        public BasicHeader(Dictionary<string, string> parsedSwiftMessage)
        {
            string swiftSection = parsedSwiftMessage["BasicHeader"];
            ApplicationID = swiftSection.Substring(0, 1);
            ServiceID = swiftSection.Substring(1, 2);
            SenderBIC = swiftSection.Substring(3, 12);
            SessionNumber = swiftSection.Substring(15, 4);
            SequenceNumber = swiftSection.Substring(19, 6);
        }

    }
}
