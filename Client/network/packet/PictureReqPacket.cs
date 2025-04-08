using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;

namespace Client.network.packet
{
    public class PictureReqPacket : Packet
    {
        private MemoryStream ms;
        public override byte GetDtLen()
        {
            return 0;
        }

        public override byte GetPID()
        {
            return 2;
        }

        protected override void ProcessData(NetworkStream stream)
        {
            byte[] responseHeader = new byte[HEADER_LENGTH];
            stream.Read(responseHeader, 0, HEADER_LENGTH);
            int dtLen = BitConverter.ToInt32(responseHeader, 1);

            int totalRead = 0;
            byte[] image = new byte[dtLen];
            while (totalRead < dtLen)
            {
                int byteRead = stream.Read(image, totalRead, dtLen - totalRead);
                if (byteRead == 0) break;
                totalRead += byteRead;
            }

            ms = new MemoryStream(image);
        }

        public MemoryStream GetStream()
        {
            return ms;
        }
    }
}
