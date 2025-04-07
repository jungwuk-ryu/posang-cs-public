using Client.network.packet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;

namespace Client
{
    public class Client
    {
        private bool connecting = false;
        private TcpClient cl = null;
        private NetworkStream stream;

        public bool IsConnecting()
        {
            return connecting;
        }

        public bool ConnectToServer(string svIp, int port)
        {
            if (connecting) return false;
            connecting = true;

            bool isConnected = false;

            try
            {
                cl = new TcpClient();
                cl.Connect(svIp, port);

                stream = cl.GetStream();
                isConnected = true;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
                connecting = false;
            }

            return isConnected;
        }

        public void SendPacket(Packet pk)
        {
            pk.Request(stream);
        }

        public byte[] NewHeader(byte pid, int dtLen)
        {
            byte[] header = new byte[5];
            header[0] = pid;
            BitConverter.GetBytes(dtLen).CopyTo(header, 1);

            return header;
        }

        public void CloseConnection()
        {
            if (cl != null) cl.Close();
        }

        public void ListenServer()
        {
            byte[] buff = new byte[120];
            while (true)
            {
                stream.Read(buff, 0, 110);
            }
        }
    }
}
