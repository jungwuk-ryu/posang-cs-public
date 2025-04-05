using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;

namespace Client.network.packet
{
    public class HelloPacket : Packet
    {
        int result = -1;

        public override byte GetDtLen()
        {
            return 0;
        }

        public override byte GetPID()
        {
            return 0;
        }

        protected override void ProcessData(NetworkStream stream)
        {
            byte[] data = new byte[1];
            stream.Read(data, 0, 1);

            result = data[0];
        }

        public bool HasAccepted()
        {
            return result == 1;
        }
    }
}
