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
            try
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

                            // APIPA와 루프백 주소 제외
                            if (!ip.StartsWith("169.254") && !ip.StartsWith("127."))
                                return ip;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // 예외 처리: 예외가 발생하면 빈 문자열을 반환하고 로그를 남깁니다.
                Console.WriteLine($"Error: {ex.Message}");
            }

            return "";
        }
    }
}