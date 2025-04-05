using Client.network.packet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Client
{
    public partial class LoginForm : Form
    {
        private Client client = new Client();
        private MainForm mainForm = null;

        public LoginForm()
        {
            InitializeComponent();

            FormClosed += (s, e) =>
            {
                client.CloseConnection();
            };
        }

        private void ConnectButton_Click(object sender, EventArgs e)
        {
            if (client.IsConnecting()) return;
            connectButton.Enabled = false;

            Thread t = new Thread(connectToServer);
            t.Start();
        }

        private void connectToServer()
        {
            
            if (client.IsConnecting()) return;

            setStatusMsg("접속 중 ...");

            string svIp = addressTextBox.Text.Trim();
            int port = int.Parse(portTextBox.Text.Trim());
            
            try
            {
                if (client.ConnectToServer(svIp, port))
                {
                    setStatusMsg("연결 수립됨\n인증 중");
                    HelloPacket pk = new HelloPacket();
                    client.SendPacket(pk);
                    bool accepted = pk.HasAccepted();

                    if (accepted)
                    {
                        setStatusMsg("인증 성공");
                        Invoke((MethodInvoker)(() =>
                       {
                           LaunchMainForm();
                           Hide();
                       }));
                    } else
                    {
                        setStatusMsg("인증 실패!");
                    }
                    

                    //client.ListenServer();
                }


            }
            catch (Exception e)
            {
                Console.WriteLine(e.GetType());
                setStatusMsg("서버에 접속할 수 없음 : \n" + e.Message);
            } finally
            {
                Invoke((MethodInvoker)(() => {
                    connectButton.Enabled = true;
                }));
            }
            
        }

        

        private void setStatusMsg(string str)
        {
            try
            {
                Invoke((MethodInvoker)(() =>
                {
                    statusLabel.Text = str;
                }));
            }
            catch (Exception ie)
            {
                Console.WriteLine("메시지 표시 못함 : " + ie);
            }
        }

        private void LaunchMainForm()
        {
            if (mainForm != null)
            {
                return;
            }

            mainForm = new MainForm(client); // 메인 화면 실행
            mainForm.WindowState = FormWindowState.Maximized;
            mainForm.Show();
            mainForm.FormClosed += (s, e) =>
            {
                Close();
            };
        }
    }
}
