using Client.network.packet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Client
{
    public partial class MainForm : Form
    {
        private Client cl;

        public MainForm(Client cl)
        {
            this.cl = cl;
            InitializeComponent();
            Resize += (s, e) =>
            {
                // 이 form 사이즈가 변경될 때
                Console.WriteLine("width : " + ClientSize.Width + ", height : " + ClientSize.Height);
                centerflowLayoutPanel.Height = ClientSize.Height - 20;
            };
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            searchButton.Enabled = false;
            Search();
            searchButton.Enabled = true;
        }

        private void Search()
        {
            SearchPacket pk = new SearchPacket();
            byte wh = ParseByte(waveHeightLabel.Text);
            byte cRain = CheckState2Byte(rainCB.CheckState);
            byte cSnow = CheckState2Byte(snowCB.CheckState);
            byte speedIn = ParseByte(speedInTb.Text);
            byte speedOut = ParseByte(speedOutTb.Text);
            string dir = dirTb.Text.Trim();
            dir = dir.Substring(0, Math.Min(0, dir.Length));
            byte skyIn = ParseByte(skyInTb.Text);
            byte skyOut = ParseByte(skyOutTb.Text);
            bool dateSch = schTimeCb.CheckState == CheckState.Checked;
            int startDt = int.Parse(startDateTp.Value.ToString("yyyyMMdd"));
            int endDt = int.Parse(endDateTp.Value.ToString("yyyyMMdd"));

            pk.SetData(wh, cRain, cSnow, speedIn, speedOut, dir, skyIn, skyOut, dateSch, startDt, endDt);
            cl.SendPacket(pk);

        }

        private byte ParseByte(string text)
        {
            byte ret;
            try
            {
                text = text.Trim();
                ret = Byte.Parse(text);
            }
            catch (Exception _)
            {
                ret = 127;
            }

            return ret;
        }

        private byte CheckState2Byte(CheckState state)
        {
            switch (state)
            {
                case CheckState.Indeterminate:
                    return 0;
                case CheckState.Unchecked:
                    return 1;
                default:
                    return 2;
            }
        }
    }
}
