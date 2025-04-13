using Client;
using System;
using System.Threading;
using System.Windows.Forms;

namespace Server
{
    public partial class StartForm : Form
    {
        public Server sv = null;
        private MainForm mainForm = null;

        public StartForm()
        {
            InitializeComponent();
            SetServerInfoLabel();

            FormClosed += (s, e) =>
            {
                if (sv != null)
                {
                    sv.CloseServer();
                }
            };
        }

        private void SetServerInfoLabel()
        {
            serverInfoLabel.Text = "서버 주소 : " + MyTool.GetLocalIPv4();
        }

        private void ServerStartBtn_Click(object sender, EventArgs e)
        {
            serverStartBtn.Enabled = false;
            DataManager dm = DataManager.GetInstance();
            if (dm.GetRadarIdxByName("[REDACTED]") == -1) {
                dm.AddRadar("[REDACTED]");
                dm.AddRadar("[REDACTED]");
                dm.AddRadar("[REDACTED]");
                dm.AddRadar("[REDACTED]");
                dm.AddRadar("[REDACTED]");
                dm.AddRadar("[REDACTED]");
                Console.WriteLine("기본 레이더 추가 완료!");
            }

            /*  // 샘플 데이터 추가: 총 10건, 하루당 2건씩 5일 동안 (2025-04-01 ~ 2025-04-05)
              for (int i = 0; i < 10; i++)
              {
                  // 하루당 2건씩, 0부터 4까지의 dayOffset 계산
                  int dayOffset = i / 2;  // 0,0,1,1,2,2,3,3,4,4
                                          // 날짜를 YYYYMMDD 형식으로 (예: 20250401, 20250402, …)
                  int date = 20250401 + dayOffset;
                  // 시간은 예제로 1200 (정오)로 고정
                  int timeValue = 1200;

                  // 날씨 샘플 데이터 (필요에 따라 값을 변경)
                  byte waveHeight = (byte)(10 + i);      // 파고: i에 따라 증가
                  byte rain = (byte)(i % 2);               // 비: 0과 1이 번갈아가며
                  byte snow = 0;                         // 눈: 없음
                  byte windSpeedIn = 5;                  // 풍속내
                  byte windSpeedOut = 7;                 // 풍속외
                  string direction = "N";                // 풍향: "N" (필요시 "NE", "CALM" 등으로 변경 가능)
                  byte skyIn = 30;                       // [REDACTED]
                  byte skyOut = 40;                      // [REDACTED]

                  // 날씨 데이터 추가
                  dm.AddWeatherData(date, timeValue, waveHeight, rain, snow, windSpeedIn, windSpeedOut, direction, skyIn, skyOut);

                  // 이 샘플 날씨 데이터의 ID는 (추가 순서대로) i라고 가정
                  int weatherRecordId = i;

                  // 레이더 0 ~ 5번에 대해 샘플 데이터를 추가 (각 날씨 데이터에 대응)
                  for (int radarIdx = 0; radarIdx < 6; radarIdx++)
                  {
                      // 샘플 레이더 데이터: 각 필드에 i와 radarIdx를 약간씩 더해 변화 주기
                      byte value1 = (byte)(50 + i + radarIdx);
                      byte value2 = (byte)(10 + i + radarIdx);
                      byte value3 = (byte)(20 + i + radarIdx);
                      byte value4 = (byte)(30 + i + radarIdx);
                      byte value5 = (byte)(40 + i + radarIdx);
                      byte value6 = (byte)(50 + i + radarIdx);
                      byte value7 = (byte)(60 + i + radarIdx);
                      byte value8 = (byte)(70 + i + radarIdx);
                      byte value9 = (byte)(80 + i + radarIdx);

                      dm.AddRadarData(radarIdx, weatherRecordId, value1, value2, value3, value4, value5, value6, value7, value8, value9);
                  }
              }
                Console.WriteLine("샘플 데이터 추가 완료!");
             */


            try
            {
                int port = int.Parse(portTextBox.Text.Trim());
                sv = new Server();

                Thread t = new Thread(StartServer);
                t.Start(port);

            }
            catch (Exception ex)
            {
                Console.WriteLine("오류 : " + ex.Message);
            }
            finally
            {
                serverStartBtn.Enabled = true;
            }

        }

        private void StartServer(object port)
        {
            sv.StartServer((int)port);

            this.Invoke((MethodInvoker)(() =>
            {
                mainForm = new MainForm(sv);
                mainForm.Show();

                mainForm.FormClosed += (s, e) =>
                {
                    DataManager dm = DataManager.GetInstance();
                    dm.SaveAll();
                    Close();
                };

                this.Hide();
            }));


        }
    }
}
