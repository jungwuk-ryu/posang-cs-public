using Client.network.packet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Client
{
    public partial class MainForm : Form
    {
        private SearchPacket schPk;
        private Client cl;
        private Button[] schBtns = new Button[6];

        public MainForm(Client cl)
        {
            this.cl = cl;
            InitializeComponent();
            dateTimePicker1.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            Resize += (s, e) =>
            {
                // 이 form 사이즈가 변경될 때
                Console.WriteLine("width : " + ClientSize.Width + ", height : " + ClientSize.Height);
                centerflowLayoutPanel.Height = ClientSize.Height - 20;
            };
            schBtns[0] = schZoneA1Btn;
            schBtns[1] = schZoneA2Btn;
            schBtns[2] = schZoneB1Btn;
            schBtns[3] = schZoneB2Btn;
            schBtns[4] = schZoneC1Btn;
            schBtns[5] = schZoneC2Btn;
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
            schPk = pk;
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

        private void SchRadarButtonClick(object sender, EventArgs e)
        {
            if (schPk == null) return;

            Button btn = (Button)sender;
            int idx = 0;

            for (int i = 0; i < schBtns.Length; i++)
            {
                if (schBtns[i] == btn)
                {
                    idx = i;
                    schBtns[i].Enabled = false;
                }
                else
                {
                    schBtns[i].Enabled = true;
                }
            }
            
            byte[] dt = schPk.GetRadarResult(idx);
            value1DtLb.Text = dt[0].ToString();
            value2DtLb.Text = dt[1].ToString();
            value3DtLb.Text = dt[2].ToString();
            value4DtLb.Text = dt[3].ToString();
            value5DtLb.Text = dt[4].ToString();
            value6DtLb.Text = dt[5].ToString();
            value7DtLb.Text = dt[6].ToString();
            value8DtLb.Text = dt[7].ToString();
            value9DtLb.Text = dt[8].ToString();

            
        }

        private void picBtnZoneA2_Click(object sender, EventArgs e)
        {
            PictureReqPacket pk = new PictureReqPacket();
            cl.SendPacket(pk);

            MemoryStream stream = pk.GetStream();
            pictureBox.Image = Image.FromStream(stream);
        }
    }
}
