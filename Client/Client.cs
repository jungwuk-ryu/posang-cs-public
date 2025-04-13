using Client.network.packet;
using System;
using System.Net.Sockets;
using System.Windows.Forms;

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
            if (!cl.Connected)
            {
                MessageBox.Show("서버와 연결이 끊겼습니다.");
                return;
            }
            pk.Request(stream);
        }

        public void CloseConnection()
        {
            if (cl != null) cl.Close();
        }
    }
}
