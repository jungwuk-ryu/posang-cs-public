using Client;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;

// PacketID 열거형 (예시)
public enum PacketID
{
    HELLO = 0,
    SEARCHAVG = 1,
    PICTUREREQ = 2
}

namespace Server
{
    public class Client
    {
        private TcpClient tcl;
        private IPEndPoint endpoint;

        public Client(TcpClient tcl)
        {
            this.tcl = tcl;
            this.endpoint = tcl.Client.RemoteEndPoint as IPEndPoint;
        }

        public void StartTicking()
        {
            const int HEADER_LENGTH = 5;
            NetworkStream stream = tcl.GetStream();
            int dtLen;
            byte pid; // Packet ID
            byte[] header = new byte[HEADER_LENGTH];

            try
            {
                while (stream.Read(header, 0, HEADER_LENGTH) > 0)
                {
                    pid = header[0];
                    dtLen = BitConverter.ToInt32(header, 1);
                    try
                    {
                        // HELLO 패킷 처리
                        if (pid == (byte)PacketID.HELLO)
                        {
                            // 예: HELLO 요청에 대해 1바이트 응답 전송
                            stream.Write(new byte[] { 1 }, 0, 1);
                        }
                        // SEARCHAVG 패킷 처리
                        else if (pid == (byte)PacketID.SEARCHAVG)
                        {
                            // 요청 데이터(25바이트) 읽기
                            byte[] reqData = new byte[dtLen];
                            int totalRead = 0;
                            while (totalRead < dtLen)
                            {
                                int bytesRead = stream.Read(reqData, totalRead, dtLen - totalRead);
                                if (bytesRead == 0)
                                    break;
                                totalRead += bytesRead;
                            }

                            // 요청 데이터 파싱 (19바이트 요청 payload 구성)
                            byte cWaveHeight = reqData[0];
                            byte cRain = reqData[1];
                            byte cSnow = reqData[2];
                            byte cSpeedIn = reqData[3];
                            byte cSpeedOut = reqData[4];
                            string cDirection = Encoding.UTF8.GetString(reqData, 5, 9).Trim();
                            byte cSkyIn = reqData[14];
                            byte cSkyOut = reqData[15];
                            bool cDateSch = reqData[16] == 1;
                            int cStartDate = BitConverter.ToInt32(reqData, 17); // 예시로 1바이트 정수로 처리
                            int cEndDate = BitConverter.ToInt32(reqData, 21);

                            // DataManager에서 SearchAvg 호출 (DataManager는 클라이언트와 동일한 구조를 가진다고 가정)
                            DataManager dm = DataManager.GetInstance();
                            byte[] searchResult = dm.SearchAvg(cWaveHeight, cRain, cSnow, cSpeedIn, cSpeedOut,
                                                                 cDirection, cSkyIn, cSkyOut, cDateSch, cStartDate, cEndDate);

                            // 응답 헤더 생성: pid는 SEARCHAVG, 데이터 길이는 searchResult.Length
                            byte[] responseHeader = NewHeader((byte)PacketID.SEARCHAVG, searchResult.Length);
                            stream.Write(responseHeader, 0, responseHeader.Length);
                            // 응답 데이터 전송
               
                            stream.Write(searchResult, 0, searchResult.Length);
                        } else if (pid == (byte)PacketID.PICTUREREQ)
                        {
                            byte[] reqData = new byte[dtLen];
                            int totalRead = 0;
                            while (totalRead < dtLen)
                            {
                                int bytesRead = stream.Read(reqData, totalRead, dtLen - totalRead);
                                if (bytesRead == 0)
                                    break;
                                totalRead += bytesRead;
                            }
                            DateTime dt = DateTime.FromBinary(BitConverter.ToInt64(reqData, 0));
                            string baseDir= @"C:\imgs\";
                            string ptn = dt.ToString("yyyyMMdd_HHmm");
                            string[] files = Directory.GetFiles(baseDir).Where(file => Path.GetFileName(file).Contains(ptn)).ToArray();
                            if (files.Length == 0)
                            {
                                byte[] responseHeader = NewHeader((byte)PacketID.PICTUREREQ, 0);
                                stream.Write(responseHeader, 0, responseHeader.Length);
                            }
                            else
                            {
                                Console.WriteLine("로드 : " + files[0]);
                                byte[] imageBytes = File.ReadAllBytes(files[0]);
                                byte[] responseHeader = NewHeader((byte)PacketID.PICTUREREQ, imageBytes.Length);
                                stream.Write(responseHeader, 0, responseHeader.Length);
                                stream.Write(imageBytes, 0, imageBytes.Length);
                            }
                        }
                    }
                    catch (Exception e) // 개별 패킷 처리 중 예외
                    {
                        Console.WriteLine("처리되지 않은 예외 : " + e.StackTrace);
                       

                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("클라이언트와 연결이 끊김 : " + e.Message);
                stream.Close();
                tcl.Close();
            }
        }

        public static byte[] NewHeader(byte pid, int dtLen)
        {
            byte[] header = new byte[5];
            header[0] = pid;
            BitConverter.GetBytes(dtLen).CopyTo(header, 1);
            return header;
        }

        public string GetAddress()
        {
            return endpoint.Address.ToString();
        }

        public int GetPort()
        {
            return endpoint.Port;
        }

        public bool IsConnected()
        {
            return tcl.Connected;
        }

        public bool Disconnect()
        {
            tcl.Close();
            return !tcl.Connected;
        }
    }
}
