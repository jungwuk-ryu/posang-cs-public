using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Client
{
    public class DataManager
    {
        private static readonly int RADAR_NAME_LENGTH = 20;
        private static readonly int DATA_START_INDEX = 4;
        private static readonly int RADAR_DATA_SIZE = 14;
        private static readonly int WEATHER_DATA_SIZE = 26;
        private static DataManager instance = null;
        private byte[] weatherData;
        private byte[][] radarData;
        private List<Tuple<int, int>>[] weather2RadarDtCache = new List<Tuple<int, int>>[1024 * 1024]; // [1024 * 1024][100][2]
        private List<string> radarNames = new List<string>();
        private System.Threading.Timer saveTimer;
        private readonly TimeSpan saveInterval = TimeSpan.FromMinutes(5); // 5분


        private DataManager() {
            // 타이머 초기화: 5분 후 첫 실행, 이후 5분마다 실행
            saveTimer = new System.Threading.Timer(SaveAllCallback, null, saveInterval, saveInterval);

        } 

        public static DataManager GetInstance()
        {
            if (instance == null)
            {
                instance = new DataManager();
                instance.LoadData();
            }
            return instance;
        }

        private void SaveAllCallback(object state)
        {
            try
            {
                SaveAll();
            }
            catch (Exception ex)
            {
                // 예외 처리 로깅 등
                Console.WriteLine("SaveAll 중 오류: " + ex.Message);
            }
        }

        private void LoadData()
        {
            // time.dt 파일을 읽지 않고, weather.dt 만 사용 (날씨 데이터에 날짜와 시간이 포함됨)
            weatherData = GetFileData("./weather.dt");

            byte[] radars = GetFileData("./radars.dt", 1024 * 1024);
            int lastIdx = GetLastIndex(radars);
            int radarIdx = 0;
            radarData = new byte[100][];
            for (int i = DATA_START_INDEX; i < lastIdx; i += RADAR_NAME_LENGTH)
            {
                string name = Encoding.UTF8.GetString(radars, i, RADAR_NAME_LENGTH);
                radarNames.Add(name);
                radarData[radarIdx++] = GetFileData("./" + name + ".rdt");
            }

            for (int i = 0; i < 100; i++)
            {
                byte[] rdt = radarData[i];
                if (rdt == null) continue;

                int rdtLastIdx = GetLastIndex(rdt);
                for (int j = 0; j < rdtLastIdx; j += RADAR_DATA_SIZE)
                {
                    if (rdt[j] == 0) continue; // 유효비트 확인

                    int weatherIdx = BitConverter.ToInt32(rdt, j + 1);
                    List<Tuple<int, int>> list = weather2RadarDtCache[weatherIdx];
                    if (list == null)
                    {
                        list = new List<Tuple<int, int>>();
                        weather2RadarDtCache[weatherIdx] = list;
                    }
                    list.Add(new Tuple<int, int>(i, j));
                }
            }
        }

        // 날씨 데이터 레코드를 표현하는 내부 클래스
        public class WeatherRecord
        {
            public int Index { get; set; }      // weatherData 배열 상의 시작 오프셋
            public int Date { get; set; }       // YYYYMMDD 형식 정수
            public int Time { get; set; }       // HHmm 형식 정수 (예: 930, 1230)
            public byte WaveHeight { get; set; }
            public byte Rain { get; set; }
            public byte Snow { get; set; }
            public byte WindSpeedIn { get; set; }
            public byte WindSpeedOut { get; set; }
            public string Direction { get; set; }
            public byte SkyIn { get; set; }
            public byte SkyOut { get; set; }
        }

        /// <summary>
        /// 지정된 연도와 월에 해당하는 날씨 레코드를 반환합니다.
        /// </summary>
        public List<WeatherRecord> GetWeatherRecordsByMonth(int year, int month)
        {
            List<WeatherRecord> records = new List<WeatherRecord>();
            int lastIndex = GetLastIndex(weatherData);
            Console.WriteLine("i = , " + DATA_START_INDEX + ",, lIdx " + lastIndex);
            for (int i = DATA_START_INDEX; i < lastIndex; i += WEATHER_DATA_SIZE)
            {
                // 레코드의 유효비트가 1이어야 함
                Console.WriteLine("??");

                if (weatherData[i] != 1)
                    continue;

                int date = BitConverter.ToInt32(weatherData, i + 1);
                int recordYear = date / 10000;
                int recordMonth = (date / 100) % 100;
                if (recordYear == year && recordMonth == month)
                {
                    WeatherRecord rec = new WeatherRecord();
                    rec.Index = i;
                    rec.Date = date;
                    rec.Time = BitConverter.ToInt32(weatherData, i + 5);
                    rec.WaveHeight = weatherData[i + 9];
                    rec.Rain = weatherData[i + 10];
                    rec.Snow = weatherData[i + 11];
                    rec.WindSpeedIn = weatherData[i + 12];
                    rec.WindSpeedOut = weatherData[i + 13];
                    rec.Direction = Encoding.UTF8.GetString(weatherData, i + 14, 10).Trim();
                    rec.SkyIn = weatherData[i + 24];
                    rec.SkyOut = weatherData[i + 25];
                    records.Add(rec);
                }
            }
            return records;
        }

        /// <summary>
        /// 지정된 시작 오프셋(recordIndex)에 해당하는 날씨 레코드를 삭제(유효비트를 0으로 변경)합니다.
        /// </summary>
        public bool RemoveWeatherRecord(int recordIndex)
        {
            if (recordIndex < DATA_START_INDEX || recordIndex >= weatherData.Length)
                return false;
            weatherData[recordIndex] = 0; // 유효비트를 0으로 설정하여 삭제 표시
            return true;
        }

        public bool AddRadar(string name)
        {
            // 이미 등록된 레이더인지 확인
            if (radarNames.Contains(name))
                return false;

            // 레이더 이름 목록에 추가
            radarNames.Add(name);

            // 새 레이더의 인덱스는 radarNames.Count - 1
            int newIndex = radarNames.Count - 1;

            // 배열 크기가 부족하면 확장 (예시: 10개씩 증가)
            if (newIndex >= radarData.Length)
            {
                Array.Resize(ref radarData, newIndex + 10);
            }

            // 해당 레이더에 대한 데이터 버퍼를 생성해서 저장
            // 파일이 없으면 GetFileData는 새 버퍼를 만들어 마지막 인덱스를 4로 설정합니다.
            radarData[newIndex] = GetFileData("./" + name + ".rdt");

            return true;
        }


        public bool RemoveRadar(string name)
        {
            return radarNames.Remove(name);
        }

        public int GetLastIndex(byte[] data)
        {
            return BitConverter.ToInt32(data, 0);
        }

        public void SetLastIndex(byte[] data, int idx)
        {
            BitConverter.GetBytes(idx).CopyTo(data, 0);
        }

        private byte[] GetFileData(string path)
        {
            return GetFileData(path, 1024 * 1024 * 3);
        }

        private byte[] GetFileData(string path, int extendedArea)
        {
            bool exists = File.Exists(path);
            byte[] fileData = exists ? File.ReadAllBytes(path) : new byte[0];
            int originalLength = fileData.Length;
            int bufferSize = originalLength + extendedArea;
            byte[] buffer = new byte[bufferSize];
            Array.Copy(fileData, buffer, originalLength);
            if (!exists)
            {
                SetLastIndex(buffer, 4);
            }
            return buffer;
        }

        /*
         * 레이더 데이터 구조 (RADAR_DATA_SIZE = 14):
         * [0] 유효비트, [1~4] weatherId, [5] [REDACTED], [6] [REDACTED], [7] [REDACTED], [8] [REDACTED], [9] Value5,
         * [10] [REDACTED], [11] [REDACTED], [12] [REDACTED], [13] [REDACTED]
         */

        // 찾지 못할 경우 -1 반환
        public int GetRadarIdxByName(string name)
        {
            for (int i = 0; i < radarNames.Count; i++)
            {
                if (radarNames[i].Equals(name))
                    return i;
            }
            return -1;
        }

        public void AddRadarData(int radarIdx, int weatherId, byte value1, byte value2, byte value3, byte value4, byte value5, byte value6, byte value7, byte value8, byte value9)
        {
            byte[] data = new byte[RADAR_DATA_SIZE];
            data[0] = 1; // 유효비트
            BitConverter.GetBytes(weatherId).CopyTo(data, 1);
            data[5] = value1;
            data[6] = value2;
            data[7] = value3;
            data[8] = value4;
            data[9] = value5;
            data[10] = value6;
            data[11] = value7;
            data[12] = value8;
            data[13] = value9;

            int lastIdx = GetLastIndex(radarData[radarIdx]);
            data.CopyTo(radarData[radarIdx], lastIdx);
            SetLastIndex(radarData[radarIdx], lastIdx + RADAR_DATA_SIZE);

            List<Tuple<int, int>> list = weather2RadarDtCache[weatherId];
            if (list == null)
            {
                list = new List<Tuple<int, int>>();
                weather2RadarDtCache[weatherId] = list;
            }
            list.Add(new Tuple<int, int>(radarIdx, lastIdx));
        }

        /*
         * 새 날씨 데이터 구조 (WEATHER_DATA_SIZE = 30):
         * [0]  유효비트
         * [1-4] 날짜 (int)
         * [5-8] 시간 (int)
         * [9]   파고
         * [10]  비
         * [11]  눈
         * [12]  기온
         * [13]  운량
         * [14]  운고
         * [15]  풍속내
         * [16]  풍속외
         * [17-26] 풍향 (10바이트)
         * [27]  예약 (0)
         * [28]  [REDACTED]
         * [29]  [REDACTED]
         */

        public byte[] SearchAvg(byte cWaveHeight, byte cRain, byte cSnow, byte cSpeedIn, byte cSpeedOut, string cDirection, byte cSkyIn, byte cSkyOut, bool cDateSch, int cStartDate, int cEndDate)
        {
            bool skipDir = cDirection.Equals("*");
            int weatherLastIdx = GetLastIndex(weatherData);

            // 각 레이더별 합계와 레코드 수를 저장하기 위한 배열 (최대 100개의 레이더)
            int[] radarCounts = new int[100];
            int[,] radarSums = new int[100, 9]; // 9개 필드 합계

            for (int i = DATA_START_INDEX; i < weatherLastIdx; i += WEATHER_DATA_SIZE)
            {
                if (weatherData[i] == 0) continue; // 유효하지 않은 날씨 레코드 건너뛰기

                // 날씨 데이터에서 날짜와 시간 추출 (현재 날짜 조건만 사용)
                int date = BitConverter.ToInt32(weatherData, i + 1);
                // int timeVal = BitConverter.ToInt32(weatherData, i + 5); // 필요 시 사용

                // 새 오프셋에 따른 날씨 필드 추출
                byte wh = weatherData[i + 9];
                byte rain = weatherData[i + 10];
                byte snow = weatherData[i + 11];
                // 기온 등은 평균 계산 대상이 아니므로 생략
                byte speedIn = weatherData[i + 15];
                byte speedOut = weatherData[i + 16];
                string direction = Encoding.UTF8.GetString(weatherData, i + 17, 10).Trim();
                byte skyIn = weatherData[i + 28];
                byte skyOut = weatherData[i + 29];

                // 조건 체크
                if (cRain != 0 && cRain != rain) continue;
                if (cSnow != 0 && cSnow != snow) continue;
                if (cWaveHeight != 127 && !(cWaveHeight - 5 <= wh && wh <= cWaveHeight + 5)) continue;
                if (cSpeedIn != 127 && !(cSpeedIn - 5 <= speedIn && speedIn <= cSpeedIn + 5)) continue;
                if (cSpeedOut != 127 && !(cSpeedOut - 5 <= speedOut && speedOut <= cSpeedOut + 5)) continue;
                if (cSkyIn != 127 && !(cSkyIn - 5 <= skyIn && skyIn <= cSkyIn + 5)) continue;
                if (cSkyOut != 127 && !(cSkyOut - 5 <= skyOut && skyOut <= cSkyOut + 5)) continue;

                // 날짜 조건 검사
                if (cDateSch)
                {
                    if (date < cStartDate || date > cEndDate)
                        continue;
                }

                // 현재 weather 레코드의 인덱스 계산 (weather dt 상의 순번)
                int weatherRecordId = (i - DATA_START_INDEX) / WEATHER_DATA_SIZE;
                List<Tuple<int, int>> list = weather2RadarDtCache[weatherRecordId];
                if (list == null) continue;

                // 해당 날씨 레코드에 연결된 모든 레이더 데이터 순회
                foreach (Tuple<int, int> tp in list)
                {
                    int radarId = tp.Item1;
                    byte[] radarDt = radarData[radarId];
                    int offset = tp.Item2;
                    // 레이더 데이터 구조:
                    // [0] 유효비트, [1~4] weatherId, [5] [REDACTED], [6] [REDACTED], [7] [REDACTED], [8] [REDACTED], [9] Value5,
                    // [10] [REDACTED], [11] [REDACTED], [12] [REDACTED], [13] [REDACTED]
                    // 인덱스 5부터 9개 필드를 누적
                    for (int j = 0; j < 9; j++)
                    {
                        radarSums[radarId, j] += radarDt[offset + 5 + j];
                    }
                    radarCounts[radarId]++;
                }
            }

            // 각 레이더별 평균 계산 후 결과 구성 (형식: 레이더id, 9개 평균값)
            List<byte> result = new List<byte>();
            for (int radarId = 0; radarId < 100; radarId++)
            {
                if (radarCounts[radarId] > 0)
                {
                    result.Add((byte)radarId);
                    for (int j = 0; j < 9; j++)
                    {
                        byte avg = (byte)(radarSums[radarId, j] / radarCounts[radarId]);
                        result.Add(avg);
                    }
                }
            }
            return result.ToArray();
        }

        public void AddWeatherData(int date, int timeValue, byte waveHeight, byte rain, byte snow, byte windSpeedIn, byte windSpeedOut, string direction, byte skyIn, byte skyOut)
        {
            byte[] data = new byte[WEATHER_DATA_SIZE];
            data[0] = 1; // 유효비트

            // [1-4]: 날짜
            BitConverter.GetBytes(date).CopyTo(data, 1);
            // [5-8]: 시간
            BitConverter.GetBytes(timeValue).CopyTo(data, 5);

            // [9]: 파고
            data[9] = waveHeight;
            // [10]: 비
            data[10] = rain;
            // [11]: 눈
            data[11] = snow;
            // [12]: 풍속내
            data[12] = windSpeedIn;
            // [13]: 풍속외
            data[13] = windSpeedOut;

            // [14-23]: 풍향 (10바이트)
            byte[] dirBytes = Encoding.UTF8.GetBytes(direction);
            int len = Math.Min(dirBytes.Length, 10);
            Array.Copy(dirBytes, 0, data, 14, len);
            for (int i = 14 + len; i < 24; i++)
            {
                data[i] = 32; // 공백으로 채움
            }

            // [24]: [REDACTED]
            data[24] = skyIn;
            // [25]: [REDACTED]
            data[25] = skyOut;

            int lastIdx = GetLastIndex(weatherData);
            data.CopyTo(weatherData, lastIdx);
            SetLastIndex(weatherData, lastIdx + WEATHER_DATA_SIZE);
        }
        public void SaveAll()
        {
            // 1. weather.dt 저장
            int weatherLastIdx = GetLastIndex(weatherData);
            byte[] weatherToSave = new byte[weatherLastIdx];
            Array.Copy(weatherData, weatherToSave, weatherLastIdx);
            File.WriteAllBytes("./weather.dt", weatherToSave);

            // 2. radars.dt 저장: 헤더(4바이트) + 각 레이더 이름 (고정 길이)
            int radarCount = radarNames.Count;
            int radarsBufferSize = DATA_START_INDEX + radarCount * RADAR_NAME_LENGTH;
            byte[] radarsBuffer = new byte[radarsBufferSize];
            // 헤더에 마지막 인덱스 저장
            SetLastIndex(radarsBuffer, radarsBufferSize);
            for (int i = 0; i < radarCount; i++)
            {
                string name = radarNames[i];
                // 이름을 고정 길이(RADAR_NAME_LENGTH)로 인코딩 (부족하면 0으로 패딩)
                byte[] nameBytes = Encoding.UTF8.GetBytes(name);
                byte[] paddedName = new byte[RADAR_NAME_LENGTH];
                int len = Math.Min(nameBytes.Length, RADAR_NAME_LENGTH);
                Array.Copy(nameBytes, paddedName, len);
                // radarsBuffer에 복사 (헤더 이후부터)
                Array.Copy(paddedName, 0, radarsBuffer, DATA_START_INDEX + i * RADAR_NAME_LENGTH, RADAR_NAME_LENGTH);
            }
            File.WriteAllBytes("./radars.dt", radarsBuffer);

            // 3. 각 레이더 데이터 저장
            // radarNames의 인덱스와 radarData의 인덱스가 일치한다고 가정합니다.
            for (int i = 0; i < radarCount; i++)
            {
                byte[] radarBuffer = radarData[i];
                if (radarBuffer == null)
                    continue;
                int lastIdx = GetLastIndex(radarBuffer);
                byte[] radarToSave = new byte[lastIdx];
                Array.Copy(radarBuffer, radarToSave, lastIdx);
                string filename = "./" + radarNames[i].Trim('\0') + ".rdt";
                File.WriteAllBytes(filename, radarToSave);
            }
        }

        public int GetLastWeatherDataIndex()
        {
            int lstIdx = GetLastIndex(weatherData) - WEATHER_DATA_SIZE;
            return lstIdx < 4 ? 4 : lstIdx;
        }
    }
}
