using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    class MyTool
    {
        public static string GetLocalIPv4()
        {
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                // 네트워크 인터페이스가 사용 가능한 상태인지 확인
                if (ni.OperationalStatus != OperationalStatus.Up)
                    continue;

                // 가상 어댑터, 터널링, 루프백 제외
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                    ni.Description.ToLower().Contains("virtual") ||
                    ni.Description.ToLower().Contains("tunnel"))
                    continue;

                IPInterfaceProperties ipProps = ni.GetIPProperties();

                foreach (UnicastIPAddressInformation addr in ipProps.UnicastAddresses)
                {
                    if (addr.Address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        string ip = addr.Address.ToString();

                        if (!ip.StartsWith("169.254") && !ip.StartsWith("127."))
                            return ip;
                    }
                }
            }

            return "";
        }
    }
}
