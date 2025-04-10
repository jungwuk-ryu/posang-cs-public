using Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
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
            Tuple<TcpClient, TableLayoutPanel> tp = (Tuple<TcpClient, TableLayoutPanel>)obj;
            if (sv.DisconnectCli(tp.Item1))
            {
                Console.WriteLine("강제로 연결 끊음");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            DataManager dm = DataManager.GetInstance();
            int date = int.Parse(startDateTp.Value.ToString("yyMMdd"));
            int time = 0;
            byte wh = Byte.Parse(waveHeightTb.Text.Trim());
            byte rain = (byte)(rainCB.Checked ? 1 : 0);
            byte snow = (byte)(snowCB.Checked ? 1 : 0);
            byte wdIn = Byte.Parse(speedInTb.Text.Trim());
            byte wdOut = Byte.Parse(speedOutTb.Text.Trim());
            string direction = windDirectionLabel.Text.Trim();
            byte skyIn = Byte.Parse(skyInTb.Text.Trim());
            byte skyOut = Byte.Parse(skyOutTb.Text.Trim());

            dm.AddWeatherData(date, time, wh, rain, snow, wdIn, wdOut, direction, skyIn, skyOut);
        }

        private void bulkButton_Click(object sender, EventArgs e)
        {
            MonthlyDataForm form = new MonthlyDataForm();
            form.Show();
        }
    }
}
