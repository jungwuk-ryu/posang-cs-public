using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Server
{
    public class Server
    {
        public TcpListener tr = null;
        private int port;
        private Action<Client> dcCallback = null;

        public void StartServer(int port)
        {
            this.port = port;
            tr = new TcpListener(IPAddress.Any, port);
            tr.Start();

            Console.WriteLine("서버가 시작되었습니다.");
        }

        public int GetPort()
        {
            return port;
        }

        public void StartAcceptingClients(Action<Client> joinCallback, Action<Client> disconnectCallback)
        {
            dcCallback = disconnectCallback;
            while (true)
            {
                TcpClient tcl = tr.AcceptTcpClient();
                Client cl = new Client(tcl);

                // 스레드 풀을 사용하여 클라이언트를 처리
                ThreadPool.QueueUserWorkItem(HandleClient, cl);
                joinCallback(cl);
            }
        }

        public void HandleClient(object obj)
        {
            Client cl = (Client)obj;

            cl.StartTicking(); // 패킷 처리 시작

            // 클라 연결 끊김
            if (dcCallback != null) // 연결 끊김 콜백 호출
            {
                dcCallback.Invoke(cl);
            }
        }

        public bool DisconnectCli(TcpClient cli)
        {
            cli.Close();
            return !cli.Connected;
        }

        public void CloseServer()
        {
            tr.Stop();
        }
    }
}
