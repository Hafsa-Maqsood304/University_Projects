using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Packet_Simulator
{
    public class Client
    {
        public string Message { get; set; }

        public Queue<Packet> PacketQueue { get; set; }
            = new Queue<Packet>();

        public List<Packet> CreatedPackets { get; set; }
            = new List<Packet>();

        public void CreatePackets(string message)
        {
            Message = message;

            PacketQueue.Clear();
            CreatedPackets.Clear();

            int packetID = 1;
            int sequenceNumber = 1;

            for (int i = 0; i < message.Length; i += 4)
            {
                string payload = message.Substring(
                    i, System.Math.Min(4, message.Length - i));

                Packet packet = new Packet(
                    packetID,
                    "192.168.1.1",
                    "192.168.1.2",
                    payload,
                    sequenceNumber
                );

                PacketQueue.Enqueue(packet);
                CreatedPackets.Add(packet);

                packetID++;
                sequenceNumber++;
            }
        }

        public void SendPackets(Host receiver)
        {
            while (PacketQueue.Count > 0)
            {
                Packet packet = PacketQueue.Dequeue();

                receiver.ReceivePacket(packet);
            }
        }
    }

}
