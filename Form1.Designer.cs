namespace H13fenasallite
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelPanel = new Label();
            buttonMenu1 = new Button();
            buttonMenu3 = new Button();
            buttonMenu2 = new Button();
            buttonMenu4 = new Button();
            panel2 = new Panel();
            panelIcerik = new Panel();
            panel3 = new Panel();
            label1 = new Label();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // labelPanel
            // 
            labelPanel.AutoSize = true;
            labelPanel.Font = new Font("Zalando Sans Expanded SemiBold", 24F, FontStyle.Bold);
            labelPanel.Location = new Point(363, 35);
            labelPanel.Name = "labelPanel";
            labelPanel.Size = new Size(149, 39);
            labelPanel.TabIndex = 0;
            labelPanel.Text = "PANEL";
            // 
            // buttonMenu1
            // 
            buttonMenu1.BackColor = Color.DarkRed;
            buttonMenu1.FlatStyle = FlatStyle.Flat;
            buttonMenu1.Font = new Font("Segoe UI Variable Text Semibold", 14.25F, FontStyle.Bold);
            buttonMenu1.ForeColor = SystemColors.ActiveCaptionText;
            buttonMenu1.Location = new Point(0, 110);
            buttonMenu1.Name = "buttonMenu1";
            buttonMenu1.Size = new Size(117, 37);
            buttonMenu1.TabIndex = 1;
            buttonMenu1.Text = "Menu 1";
            buttonMenu1.UseVisualStyleBackColor = false;
            buttonMenu1.Click += buttonMenu1_Click;
            // 
            // buttonMenu3
            // 
            buttonMenu3.BackColor = Color.DarkOliveGreen;
            buttonMenu3.FlatStyle = FlatStyle.Flat;
            buttonMenu3.Font = new Font("Segoe UI Variable Text Semibold", 14.25F, FontStyle.Bold);
            buttonMenu3.ForeColor = SystemColors.ActiveCaptionText;
            buttonMenu3.Location = new Point(0, 196);
            buttonMenu3.Name = "buttonMenu3";
            buttonMenu3.Size = new Size(117, 37);
            buttonMenu3.TabIndex = 2;
            buttonMenu3.Text = "Menu 3";
            buttonMenu3.UseVisualStyleBackColor = false;
            buttonMenu3.Click += buttonMenu3_Click;
            // 
            // buttonMenu2
            // 
            buttonMenu2.BackColor = Color.Coral;
            buttonMenu2.FlatStyle = FlatStyle.Flat;
            buttonMenu2.Font = new Font("Segoe UI Variable Text Semibold", 14.25F, FontStyle.Bold);
            buttonMenu2.ForeColor = SystemColors.ActiveCaptionText;
            buttonMenu2.Location = new Point(0, 153);
            buttonMenu2.Name = "buttonMenu2";
            buttonMenu2.Size = new Size(117, 37);
            buttonMenu2.TabIndex = 3;
            buttonMenu2.Text = "Menu 2";
            buttonMenu2.UseVisualStyleBackColor = false;
            buttonMenu2.Click += buttonMenu2_Click;
            // 
            // buttonMenu4
            // 
            buttonMenu4.BackColor = Color.SteelBlue;
            buttonMenu4.FlatStyle = FlatStyle.Flat;
            buttonMenu4.Font = new Font("Segoe UI Variable Text Semibold", 14.25F, FontStyle.Bold);
            buttonMenu4.ForeColor = SystemColors.ActiveCaptionText;
            buttonMenu4.Location = new Point(0, 239);
            buttonMenu4.Name = "buttonMenu4";
            buttonMenu4.Size = new Size(117, 37);
            buttonMenu4.TabIndex = 4;
            buttonMenu4.Text = "Menu 4";
            buttonMenu4.UseVisualStyleBackColor = false;
            buttonMenu4.Click += buttonMenu4_Click;
            // 
            // panel2
            // 
            panel2.Location = new Point(123, 110);
            panel2.Name = "panel2";
            panel2.Size = new Size(783, 437);
            panel2.TabIndex = 5;
            // 
            // panelIcerik
            // 
            panelIcerik.BackColor = SystemColors.ActiveBorder;
            panelIcerik.Location = new Point(126, 110);
            panelIcerik.Name = "panelIcerik";
            panelIcerik.Size = new Size(780, 425);
            panelIcerik.TabIndex = 5;
            // 
            // panel3
            // 
            panel3.Controls.Add(label1);
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(906, 104);
            panel3.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(391, 27);
            label1.Name = "label1";
            label1.Size = new Size(101, 45);
            label1.TabIndex = 0;
            label1.Text = "Panel";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(907, 535);
            Controls.Add(panel3);
            Controls.Add(panelIcerik);
            Controls.Add(buttonMenu4);
            Controls.Add(buttonMenu2);
            Controls.Add(buttonMenu3);
            Controls.Add(buttonMenu1);
            Name = "Form1";
            Text = "Desktop Utility App Launcher & Dashboard";
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button buttonMenu1;
        private Label labelPanel;
        private Panel panel2;
        private Button buttonMenu3;
        private Button buttonMenu2;
        private Button buttonMenu4;
        private Panel panelIcerik;
        private Panel panel3;
        private Label label1;
    }
}
