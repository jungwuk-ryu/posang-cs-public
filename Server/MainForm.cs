using Client;
using System;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace Server
{
    public partial class MainForm : Form
    {
        private Server sv;

        public MainForm(Server sv)
        {
            this.sv = sv;
            Thread t = new Thread(ReadyServer);
            t.Start();

            InitializeComponent();
            ShowServerInfo();
        }

        private void ReadyServer()
        {
            sv.StartAcceptingClients(ClientJoinHandler, ClientDisconnectHandler);
        }

        private void ClientJoinHandler(Client cl)
        {
            Invoke((MethodInvoker)(() =>
             {
                 AddClient(cl);
             }));
        }

        private void ShowServerInfo()
        {
            svIpLabel.Text = "서버 주소 : " + MyTool.GetLocalIPv4() + " , 포트 : " + sv.GetPort();
        }

        private void ClientDisconnectHandler(Client cl)
        {
            string addStr = cl.GetAddress();
            int port = cl.GetPort();

            Control[] controls = joinedCliFlowLayoutPanel.Controls.Find(addStr + ":" + port + ":tlp", false);
            foreach (var con in controls)
            {
                Invoke((MethodInvoker)(() =>
                {
                    joinedCliFlowLayoutPanel.Controls.Remove(con);
                }));

            }

        }

        public void AddClient(Client cl)
        {
            string addStr = cl.GetAddress();
            int port = cl.GetPort();

            // 
            // label
            // 
            Label clLb = new Label();
            clLb.AutoSize = true;
            clLb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            clLb.Dock = System.Windows.Forms.DockStyle.Fill;
            clLb.Location = new System.Drawing.Point(5, 5);
            clLb.Margin = new System.Windows.Forms.Padding(5);
            clLb.Size = new System.Drawing.Size(90, 24);
            clLb.TabIndex = 0;
            clLb.Text = addStr + " : " + port;
            clLb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button
            // 
            Button clBtn = new Button();
            clBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            clBtn.Location = new System.Drawing.Point(103, 3);
            clBtn.Size = new System.Drawing.Size(94, 28);
            clBtn.TabIndex = 1;
            clBtn.Text = "끊기";
            clBtn.UseVisualStyleBackColor = true;


            // 
            // tableLayoutPanel
            // 
            TableLayoutPanel tlp = new TableLayoutPanel();
            tlp.ColumnCount = 2;
            tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            tlp.Controls.Add(clLb, 0, 0);
            tlp.Controls.Add(clBtn, 1, 0);
            tlp.Location = new System.Drawing.Point(3, 3);
            tlp.RowCount = 1;
            tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            tlp.Size = new System.Drawing.Size(200, 34);
            tlp.TabIndex = 0;
            tlp.Name = addStr + ":" + port + ":tlp";

            clBtn.Click += new System.EventHandler((s, e) =>
            {
                Thread t = new Thread(DisconnectBtnClick);
                t.Start(Tuple.Create(cl, tlp));
            });

            joinedCliFlowLayoutPanel.Controls.Add(tlp);
        }

        private void DisconnectBtnClick(object obj)
        {
            Tuple<Client, TableLayoutPanel> tp = (Tuple<Client, TableLayoutPanel>)obj;
            if (tp.Item1.Disconnect())
            {
                Console.WriteLine("강제로 연결 끊음");
            }
        }

        private void RadarDataAddButton(object sender, EventArgs e)
        {
            try
            {
                DataManager dm = DataManager.GetInstance();

                int radarIndex = radarCb.SelectedIndex;

                if (radarIndex == -1)
                {
                    MessageBox.Show("레이더를 선택하지 않았습니다.");
                    return;
                }

                int lastWeatherDataIndex = dm.GetLastWeatherDataIndex();

                // 각 텍스트박스의 값을 안전하게 파싱
                byte value1 = Byte.Parse(value1Tb.Text.Trim());
                byte value2 = Byte.Parse(value2Tb.Text.Trim());
                byte value3 = Byte.Parse(value3Tb.Text.Trim());
                byte value4 = Byte.Parse(value4Tb.Text.Trim());
                byte value5 = Byte.Parse(value5Tb.Text.Trim());
                byte value6 = Byte.Parse(value6Tb.Text.Trim());
                byte value7 = Byte.Parse(value7Tb.Text.Trim());
                byte value8 = Byte.Parse(value8Tb.Text.Trim());
                byte value9 = Byte.Parse(value9Tb.Text.Trim());

                // 데이터 추가 시도
                dm.AddRadarData(radarIndex, lastWeatherDataIndex, value1, value2, value3, value4, value5, value6, value7, value8, value9);

                // 성공 메시지
                MessageBox.Show("레이더 데이터가 성공적으로 추가되었습니다.", "성공", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 입력 필드 초기화
                value1Tb.Clear();
                value2Tb.Clear();
                value3Tb.Clear();
                value4Tb.Clear();
                value5Tb.Clear();
                value6Tb.Clear();
                value7Tb.Clear();
                value8Tb.Clear();
                value9Tb.Clear();
                radarCb.SelectedIndex = -1;
            }
            catch (FormatException)
            {
                MessageBox.Show("모든 입력란에 유효한 숫자를 입력해 주세요.", "입력 오류", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"데이터 추가 중 오류가 발생했습니다: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pasteDataBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string clipboardText = Clipboard.GetText();

                if (string.IsNullOrWhiteSpace(clipboardText))
                {
                    MessageBox.Show("클립보드에 텍스트 데이터가 없습니다.");
                    return;
                }

                DataManager.GetInstance().AddFullDataFromClipboard(clipboardText);
                MessageBox.Show("클립보드 데이터를 성공적으로 추가했습니다.", "성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"데이터 추가 중 오류 발생: {ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
