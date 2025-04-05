
namespace Server
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.mainFlowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.svIpLabel = new System.Windows.Forms.Label();
            this.joinedCliLabel = new System.Windows.Forms.Label();
            this.joinedCliFlowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.mainFlowLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainFlowLayoutPanel
            // 
            this.mainFlowLayoutPanel.Controls.Add(this.svIpLabel);
            this.mainFlowLayoutPanel.Controls.Add(this.joinedCliLabel);
            this.mainFlowLayoutPanel.Controls.Add(this.joinedCliFlowLayoutPanel);
            this.mainFlowLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainFlowLayoutPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.mainFlowLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this.mainFlowLayoutPanel.Name = "mainFlowLayoutPanel";
            this.mainFlowLayoutPanel.Size = new System.Drawing.Size(800, 450);
            this.mainFlowLayoutPanel.TabIndex = 0;
            // 
            // svIpLabel
            // 
            this.svIpLabel.AutoSize = true;
            this.svIpLabel.Location = new System.Drawing.Point(3, 0);
            this.svIpLabel.Name = "svIpLabel";
            this.svIpLabel.Size = new System.Drawing.Size(65, 12);
            this.svIpLabel.TabIndex = 0;
            this.svIpLabel.Text = "서버 주소 :";
            // 
            // joinedCliLabel
            // 
            this.joinedCliLabel.AutoSize = true;
            this.joinedCliLabel.Location = new System.Drawing.Point(3, 12);
            this.joinedCliLabel.Name = "joinedCliLabel";
            this.joinedCliLabel.Size = new System.Drawing.Size(105, 12);
            this.joinedCliLabel.TabIndex = 1;
            this.joinedCliLabel.Text = "접속한 클라이언트";
            // 
            // joinedCliFlowLayoutPanel
            // 
            this.joinedCliFlowLayoutPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.joinedCliFlowLayoutPanel.Location = new System.Drawing.Point(3, 27);
            this.joinedCliFlowLayoutPanel.Name = "joinedCliFlowLayoutPanel";
            this.joinedCliFlowLayoutPanel.Size = new System.Drawing.Size(200, 100);
            this.joinedCliFlowLayoutPanel.TabIndex = 2;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.mainFlowLayoutPanel);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.mainFlowLayoutPanel.ResumeLayout(false);
            this.mainFlowLayoutPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel mainFlowLayoutPanel;
        private System.Windows.Forms.Label svIpLabel;
        private System.Windows.Forms.Label joinedCliLabel;
        private System.Windows.Forms.FlowLayoutPanel joinedCliFlowLayoutPanel;
    }
}