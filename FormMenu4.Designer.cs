namespace H13fenasallite
{
    partial class FormMenu4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMenu4));
            button1 = new Button();
            buttonKucuk = new Button();
            buttonBuyuk = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            comboBox1 = new ComboBox();
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(0, 0);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // buttonKucuk
            // 
            buttonKucuk.Location = new Point(385, 85);
            buttonKucuk.Name = "buttonKucuk";
            buttonKucuk.Size = new Size(75, 59);
            buttonKucuk.TabIndex = 1;
            buttonKucuk.Text = "kucuk";
            buttonKucuk.UseVisualStyleBackColor = true;
            buttonKucuk.Click += buttonKucuk_Click;
            // 
            // buttonBuyuk
            // 
            buttonBuyuk.Location = new Point(385, 43);
            buttonBuyuk.Name = "buttonBuyuk";
            buttonBuyuk.Size = new Size(75, 23);
            buttonBuyuk.TabIndex = 2;
            buttonBuyuk.Text = "Buyuk";
            buttonBuyuk.UseVisualStyleBackColor = true;
            buttonBuyuk.Click += buttonBuyuk_Click;
            // 
            // label1
            // 
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Location = new Point(385, 208);
            label1.Name = "label1";
            label1.Size = new Size(47, 25);
            label1.TabIndex = 3;
            label1.Text = "label1";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(466, 137);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(184, 116);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "1", "2", "3" });
            comboBox1.Location = new Point(494, 14);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 5;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(379, 453);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Location = new Point(385, 294);
            panel1.Name = "panel1";
            panel1.Size = new Size(75, 75);
            panel1.TabIndex = 1;
            // 
            // FormMenu4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(689, 450);
            Controls.Add(panel1);
            Controls.Add(groupBox1);
            Controls.Add(comboBox1);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(buttonBuyuk);
            Controls.Add(buttonKucuk);
            Name = "FormMenu4";
            Text = "FormMenu4";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button buttonKucuk;
        private Button buttonBuyuk;
        private Label label1;
        private PictureBox pictureBox1;
        private ComboBox comboBox1;
        private GroupBox groupBox1;
        private Panel panel1;
    }
}