using System;
using System.Net.Sockets;
using System.Text;

namespace Client.network.packet
{
    public class SearchPacket : Packet
    {
        // 요청 데이터를 저장할 필드 (총 19바이트)
        private byte[] requestData;
        byte[] rpData = null;

        public override byte GetDtLen()
        {
            return 19;
        }

        public override byte GetPID()
        {
            return 1;
        }

        /// 
        /// 요청 데이터를 19바이트 페이로드로 구성합니다.
        /// 
        /// 구성 레이아웃:
        /// [0]   : cWaveHeight
        /// [1]   : cRain
        /// [2]   : cSnow
        /// [3]   : cSpeedIn
        /// [4]   : cSpeedOut
        /// [5-13]: cDirection (9바이트, 부족하면 공백으로 패딩)
        /// [14]  : cSkyIn
        /// [15]  : cSkyOut
        /// [16]  : cDateSch (true:1, false:0)
        /// [17~20]  : cStartDate (int, 20250405)
        /// [21~24]  : cEndDate (int)
        /// 
        public void SetData(byte cWaveHeight, byte cRain, byte cSnow, byte cSpeedIn, byte cSpeedOut, string cDirection, byte cSkyIn, byte cSkyOut, bool cDateSch, int cStartDate, int cEndDate)
        {
            requestData = new byte[25];
            requestData[0] = cWaveHeight;
            requestData[1] = cRain;
            requestData[2] = cSnow;
            requestData[3] = cSpeedIn;
            requestData[4] = cSpeedOut;

            // cDirection를 UTF8로 인코딩하여 9바이트 고정 필드에 기록 (부족하면 공백으로 채움)
            byte[] dirBytes = Encoding.UTF8.GetBytes(cDirection);
            int copyLength = Math.Min(dirBytes.Length, 9);
            Array.Copy(dirBytes, 0, requestData, 5, copyLength);
            for (int i = 5 + copyLength; i < 14; i++)
            {
                requestData[i] = 0x20; // 공백 (ASCII 32)
            }

            requestData[14] = cSkyIn;
            requestData[15] = cSkyOut;
            requestData[16] = (byte)(cDateSch ? 1 : 0);
            BitConverter.GetBytes(cStartDate).CopyTo(requestData, 17);
            BitConverter.GetBytes(cEndDate).CopyTo(requestData, 21);
            
        }

        /// 헤더 전송 후, 요청 데이터(requestData)를 먼저 보내고, 
        /// 9*6 (54) 바이트의 응답 데이터를 읽어 처리합니다.
        protected override void ProcessData(NetworkStream stream)
        {
            // 리퀘스트 페이로드 전송

            if (requestData != null)
            {
                stream.Write(requestData, 0, requestData.Length);
            }


            // 응답 헤더 읽기 
            byte[] responseHeader = new byte[HEADER_LENGTH];
            stream.Read(responseHeader, 0, HEADER_LENGTH);
            int dtLen = BitConverter.ToInt32(responseHeader, 1);


            rpData = new byte[dtLen];
            int totalRead = 0;
            while (totalRead < dtLen)
            {
                int bytesRead = stream.Read(rpData, totalRead, dtLen - totalRead);
                if (bytesRead == 0)
                {
                    // 스트림 종료 또는 에러
                    break;
                }

                totalRead += bytesRead;
                Console.WriteLine("읽음 : " + totalRead);
            }


            Console.WriteLine("받은 데이터: " + BitConverter.ToString(rpData));
        }

        public byte[] GetRadarResult(int idx)
        {
            byte[] ret = new byte[9];

            for (int i = 0; i < rpData.Length; i += 10)
            {
                if (rpData[i] == idx)
                {
                    Array.Copy(rpData, i + 1, ret, 0, 9);
                }
            }

            return ret;
        }
    }
}
