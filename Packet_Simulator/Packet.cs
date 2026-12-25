using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Packet_Simulator
{
        public class Packet
        {
            public int PacketID { get; set; }
            public string SourceIP { get; set; }
            public string DestinationIP { get; set; }
            public string Payload { get; set; }
            public int SequenceNumber { get; set; }

            public Packet(int id, string sourceIP,
                          string destinationIP, string payload,
                          int sequenceNumber)
            {
                PacketID = id;
                SourceIP = sourceIP;
                DestinationIP = destinationIP;
                Payload = payload;
                SequenceNumber = sequenceNumber;
            }
        }
}
