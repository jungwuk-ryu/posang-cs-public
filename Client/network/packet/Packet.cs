using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;

namespace Client.network.packet
{
    public abstract class Packet
    {
        static protected readonly int HEADER_LENGTH = 5;

        public static byte[] NewHeader(byte pid, int dtLen)
        {
            byte[] header = new byte[5];
            header[0] = pid;
            BitConverter.GetBytes(dtLen).CopyTo(header, 1);

            return header;
        }

        public abstract byte GetPID();
        public abstract byte GetDtLen();

        public void Request(NetworkStream stream)
        {
            SendHeader(stream);
            ProcessData(stream);
        }

        protected void SendHeader(NetworkStream stream)
        {
            byte[] header = NewHeader(GetPID(), GetDtLen());
            stream.Write(header, 0, HEADER_LENGTH);
        }

        protected abstract void ProcessData(NetworkStream stream);

    }
}
