using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace Client
{
    public class DataManager
    {
        private const int RADAR_NAME_LENGTH = 20, DATA_START_INDEX = 4, RADAR_DATA_SIZE = 14, WEATHER_DATA_SIZE = 26;
        private static DataManager instance = null;
        private byte[] weatherData;
        private byte[][] radarData;
        // weather2RadarDtCache[weather 인덱스] = List<(radarIndex, offset)>
        private List<Tuple<int, int>>[] weather2RadarDtCache = new List<Tuple<int, int>>[1024 * 1024];
        private List<string> radarNames = new List<string>();
        private Timer saveTimer;
        private readonly TimeSpan saveInterval = TimeSpan.FromMinutes(5);

        private DataManager()
        {
            saveTimer = new Timer(SaveAllCallback, null, saveInterval, saveInterval);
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
            try { SaveAll(); }
            catch (Exception ex) { Console.WriteLine("SaveAll 오류: " + ex.Message); }
        }

        private void LoadData()
        {
            weatherData = GetFileData("./weather.dt");
            byte[] radars = GetFileData("./radars.dt", 1024 * 1024);
            int lastIdx = GetLastIndex(radars), radarIdx = 0;
            radarData = new byte[100][];
            for (int i = DATA_START_INDEX; i < lastIdx; i += RADAR_NAME_LENGTH)
            {
                string name = Encoding.UTF8.GetString(radars, i, RADAR_NAME_LENGTH).Trim('\0', ' ');
                radarNames.Add(name);
                radarData[radarIdx++] = GetFileData("./" + name + ".rdt");
            }

            // 각 레이더 파일의 데이터를 분석하여 weather2RadarDtCache 구성
            for (int i = 0; i < 100; i++)
            {
                byte[] rdt = radarData[i];
                if (rdt == null) continue;
                int rdtLast = GetLastIndex(rdt);
                for (int j = 0; j < rdtLast; j += RADAR_DATA_SIZE)
                {
                    if (rdt[j] == 0) continue;
                    int weatherIdx = BitConverter.ToInt32(rdt, j + 1);
                    if (weather2RadarDtCache[weatherIdx] == null)
                        weather2RadarDtCache[weatherIdx] = new List<Tuple<int, int>>();
                    weather2RadarDtCache[weatherIdx].Add(new Tuple<int, int>(i, j));
                }
            }
        }

        // 날씨 데이터 레코드 클래스 (유효비트, 날짜, 시간 등)
        public class WeatherRecord
        {
            public int Index { get; set; }
            public int Date { get; set; }
            public int Time { get; set; }
            public byte WaveHeight, Rain, Snow, WindSpeedIn, WindSpeedOut;
            public string Direction;
            public byte SkyIn, SkyOut;
        }

        public List<WeatherRecord> GetWeatherRecordsByMonth(int year, int month)
        {
            List<WeatherRecord> recs = new List<WeatherRecord>();
            int lastIdx = GetLastIndex(weatherData);
            for (int i = DATA_START_INDEX; i < lastIdx; i += WEATHER_DATA_SIZE)
            {
                if (weatherData[i] != 1)
                    continue;
                int date = BitConverter.ToInt32(weatherData, i + 1);
                int recYear = date / 10000, recMonth = (date / 100) % 100;
                if (recYear == year && recMonth == month)
                {
                    recs.Add(new WeatherRecord
                    {
                        Index = i,
                        Date = date,
                        Time = BitConverter.ToInt32(weatherData, i + 5),
                        WaveHeight = weatherData[i + 9],
                        Rain = weatherData[i + 10],
                        Snow = weatherData[i + 11],
                        WindSpeedIn = weatherData[i + 12],
                        WindSpeedOut = weatherData[i + 13],
                        Direction = Encoding.UTF8.GetString(weatherData, i + 14, 10).Trim(),
                        SkyIn = weatherData[i + 24],
                        SkyOut = weatherData[i + 25]
                    });
                }
            }
            return recs;
        }

        public bool RemoveWeatherRecord(int idx)
        {
            if (idx < DATA_START_INDEX || idx >= weatherData.Length)
                return false;
            weatherData[idx] = 0;
            return true;
        }

        public bool AddRadar(string name)
        {
            if (radarNames.Contains(name))
                return false;
            radarNames.Add(name);
            int newIndex = radarNames.Count - 1;
            if (newIndex >= radarData.Length)
                Array.Resize(ref radarData, newIndex + 10);
            radarData[newIndex] = GetFileData("./" + name + ".rdt");
            return true;
        }

        public bool RemoveRadar(string name) => radarNames.Remove(name);

        // 헤더(첫 4바이트)를 활용하여 마지막 인덱스를 관리
        public int GetLastIndex(byte[] data) => BitConverter.ToInt32(data, 0);
        public void SetLastIndex(byte[] data, int idx) => BitConverter.GetBytes(idx).CopyTo(data, 0);

        // 파일에서 데이터를 읽은 후 extendedArea 만큼의 여유 공간을 포함한 버퍼 반환
        private byte[] GetFileData(string path, int extArea = 1024 * 1024 * 3)
        {
            bool exists = File.Exists(path);
            byte[] fileData = exists ? File.ReadAllBytes(path) : new byte[0];
            int orig = fileData.Length;
            byte[] buffer = new byte[orig + extArea];
            Array.Copy(fileData, buffer, orig);
            if (!exists)
                SetLastIndex(buffer, DATA_START_INDEX);
            return buffer;
        }

        // 버퍼에 data를 추가하고 마지막 인덱스를 업데이트하는 헬퍼
        private int AppendData(byte[] buffer, byte[] data, int length)
        {
            int last = GetLastIndex(buffer);
            Array.Copy(data, 0, buffer, last, length);
            SetLastIndex(buffer, last + length);
            return last;
        }

        // 고정 길이 문자열(byte[]) 반환 (부족한 부분은 0 또는 공백)
        private byte[] GetPaddedString(string s, int len)
        {
            byte[] bytes = new byte[len];
            byte[] sBytes = Encoding.UTF8.GetBytes(s);
            Array.Copy(sBytes, bytes, Math.Min(sBytes.Length, len));
            return bytes;
        }

        // radarNames 리스트에서 이름에 해당하는 인덱스 반환 (없으면 -1)
        public int GetRadarIdxByName(string name) => radarNames.IndexOf(name);

        public void AddRadarData(int radarIdx, int weatherId, byte value1, byte value2, byte value3, byte value4, byte value5, byte value6, byte value7, byte value8, byte value9)
        {
            byte[] data = new byte[RADAR_DATA_SIZE];
            data[0] = 1;
            BitConverter.GetBytes(weatherId).CopyTo(data, 1);
            data[5] = value1; data[6] = value2; data[7] = value3; data[8] = value4; data[9] = value5;
            data[10] = value6; data[11] = value7; data[12] = value8; data[13] = value9;
            int last = AppendData(radarData[radarIdx], data, RADAR_DATA_SIZE);
            if (weather2RadarDtCache[weatherId] == null)
                weather2RadarDtCache[weatherId] = new List<Tuple<int, int>>();
            weather2RadarDtCache[weatherId].Add(new Tuple<int, int>(radarIdx, last));
        }

        public byte[] SearchAvg(byte cWave, byte cRain, byte cSnow, byte cSpeedIn, byte cSpeedOut, string cDir, byte cSkyIn, byte cSkyOut, bool cDateSch, int cStart, int cEnd)
        {
            int wLast = GetLastIndex(weatherData);
            int[] radarCounts = new int[100];
            int[,] radarSums = new int[100, 9];
            for (int i = DATA_START_INDEX; i < wLast; i += WEATHER_DATA_SIZE)
            {
                if (weatherData[i] == 0) continue;
                int date = BitConverter.ToInt32(weatherData, i + 1);
                byte wh = weatherData[i + 9], rain = weatherData[i + 10], snow = weatherData[i + 11],
                     speedIn = weatherData[i + 15], speedOut = weatherData[i + 16],
                     skyIn = weatherData[i + 28], skyOut = weatherData[i + 29];
                string dir = Encoding.UTF8.GetString(weatherData, i + 17, 10).Trim();
                if (cRain != 0 && cRain != rain) continue;
                if (cSnow != 0 && cSnow != snow) continue;
                if (cWave != 127 && !(cWave - 5 <= wh && wh <= cWave + 5)) continue;
                if (cSpeedIn != 127 && !(cSpeedIn - 5 <= speedIn && speedIn <= cSpeedIn + 5)) continue;
                if (cSpeedOut != 127 && !(cSpeedOut - 5 <= speedOut && speedOut <= cSpeedOut + 5)) continue;
                if (cSkyIn != 127 && !(cSkyIn - 5 <= skyIn && skyIn <= cSkyIn + 5)) continue;
                if (cSkyOut != 127 && !(cSkyOut - 5 <= skyOut && skyOut <= cSkyOut + 5)) continue;
                if (cDateSch && (date < cStart || date > cEnd)) continue;

                int weatherRecordId = (i - DATA_START_INDEX) / WEATHER_DATA_SIZE;
                var list = weather2RadarDtCache[weatherRecordId];
                if (list == null) continue;
                foreach (var tp in list)
                {
                    int radarId = tp.Item1;
                    byte[] rdt = radarData[radarId];
                    int offset = tp.Item2;
                    for (int j = 0; j < 9; j++)
                        radarSums[radarId, j] += rdt[offset + 5 + j];
                    radarCounts[radarId]++;
                }
            }
            List<byte> res = new List<byte>();
            for (int rid = 0; rid < 100; rid++)
            {
                if (radarCounts[rid] > 0)
                {
                    res.Add((byte)rid);
                    for (int j = 0; j < 9; j++)
                        res.Add((byte)(radarSums[rid, j] / radarCounts[rid]));
                }
            }
            return res.ToArray();
        }

        public int AddWeatherData(int date, int timeVal, byte waveHeight, byte rain, byte snow, byte windIn, byte windOut, string direction, byte skyIn, byte skyOut)
        {
            byte[] data = new byte[WEATHER_DATA_SIZE];
            data[0] = 1;
            BitConverter.GetBytes(date).CopyTo(data, 1);
            BitConverter.GetBytes(timeVal).CopyTo(data, 5);
            data[9] = waveHeight; data[10] = rain; data[11] = snow;
            data[12] = windIn; data[13] = windOut;
            Array.Copy(GetPaddedString(direction, 10), 0, data, 14, 10);
            data[24] = skyIn; data[25] = skyOut;

            int weatherId = AppendData(weatherData, data, WEATHER_DATA_SIZE);  // 데이터를 추가하고 해당 인덱스를 반환

            return weatherId;
        }

        // 버퍼 내용 중 실제 데이터만 잘라 파일에 저장하는 헬퍼
        private void SaveBuffer(string path, byte[] buffer)
        {
            int last = GetLastIndex(buffer);
            byte[] toSave = new byte[last];
            Array.Copy(buffer, toSave, last);
            File.WriteAllBytes(path, toSave);
        }

        public void SaveAll()
        {
            SaveBuffer("./weather.dt", weatherData);
            int radarCount = radarNames.Count;
            byte[] radarsBuffer = new byte[DATA_START_INDEX + radarCount * RADAR_NAME_LENGTH];
            SetLastIndex(radarsBuffer, radarsBuffer.Length);
            for (int i = 0; i < radarCount; i++)
            {
                byte[] padded = GetPaddedString(radarNames[i], RADAR_NAME_LENGTH);
                Array.Copy(padded, 0, radarsBuffer, DATA_START_INDEX + i * RADAR_NAME_LENGTH, RADAR_NAME_LENGTH);
            }
            File.WriteAllBytes("./radars.dt", radarsBuffer);
            for (int i = 0; i < radarCount; i++)
            {
                if (radarData[i] == null)
                    continue;
                SaveBuffer("./" + radarNames[i].Trim('\0') + ".rdt", radarData[i]);
            }
        }

        public int GetLastWeatherDataIndex()
        {
            int lst = GetLastIndex(weatherData) - WEATHER_DATA_SIZE;
            return lst < DATA_START_INDEX ? DATA_START_INDEX : lst;
        }

        public void AddFullDataFromClipboard(string clipboardText)
        {
            var lines = clipboardText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                var parts = line.Split('\t');
                if (parts.Length < 76)
                    continue;

                // ----- [날씨 데이터] -----
                int date = int.Parse(parts[0]);
                int timeVal = int.Parse(parts[1]);
                byte waveHeight = byte.Parse(parts[2]);
                byte rain = byte.Parse(parts[3]);
                byte snow = byte.Parse(parts[4]);
                byte windIn = byte.Parse(parts[5]);
                byte windOut = byte.Parse(parts[6]);
                string direction = parts[7];
                byte skyIn = byte.Parse(parts[8]);
                byte skyOut = byte.Parse(parts[9]);

                int weatherId = AddWeatherData(date, timeVal, waveHeight, rain, snow, windIn, windOut, direction, skyIn, skyOut);

                // ----- [레이더 데이터] -----
                for (int i = 0; i < 6; i++) // i = 0~5 → radarIdx로 사용
                {
                    int offset = 10 + i * 11;

                    byte value1 = byte.Parse(parts[offset]);
                    byte value2 = byte.Parse(parts[offset + 1]);
                    byte value3 = byte.Parse(parts[offset + 2]);
                    byte value4 = byte.Parse(parts[offset + 3]);
                    byte value5 = byte.Parse(parts[offset + 4]);
                    byte value6 = byte.Parse(parts[offset + 5]);
                    byte value7 = byte.Parse(parts[offset + 6]);
                    byte value8 = byte.Parse(parts[offset + 7]);
                    byte value9 = byte.Parse(parts[offset + 8]);

                    AddRadarData(i, weatherId, value1, value2, value3, value4, value5, value6, value7, value8, value9);
                }
            }
        }


    }
}
      