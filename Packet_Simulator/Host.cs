using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Packet_Simulator
{
        public class Host
        {
            public Queue<Packet> ReceivedQueue { get; set; }
                = new Queue<Packet>();

            public void ReceivePacket(Packet packet)
            {
                ReceivedQueue.Enqueue(packet);
            }

            public string ReassembleMessage()
            {
                List<Packet> packets =
                    new List<Packet>(ReceivedQueue);

                packets.Sort((a, b) =>
                    a.SequenceNumber.CompareTo(b.SequenceNumber));

                StringBuilder message = new StringBuilder();

                foreach (Packet packet in packets)
                {
                    message.Append(packet.Payload);
                }

                return message.ToString();
            }

            public void ClearReceivedPackets()
            {
                ReceivedQueue.Clear();
            }
        }

}
