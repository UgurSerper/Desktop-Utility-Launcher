namespace H13fenasallite
{
    partial class FormMenu1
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
            components = new System.ComponentModel.Container();
            labelSayac = new Label();
            buttonBasla = new Button();
            listBox1 = new ListBox();
            buttonDurdur = new Button();
            buttonSifirla = new Button();
            buttonTur = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // labelSayac
            // 
            labelSayac.AutoSize = true;
            labelSayac.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            labelSayac.Location = new Point(63, 21);
            labelSayac.Name = "labelSayac";
            labelSayac.Size = new Size(157, 40);
            labelSayac.TabIndex = 0;
            labelSayac.Text = "00 : 00 : 00";
            // 
            // buttonBasla
            // 
            buttonBasla.Location = new Point(0, 88);
            buttonBasla.Name = "buttonBasla";
            buttonBasla.Size = new Size(75, 23);
            buttonBasla.TabIndex = 1;
            buttonBasla.Text = "Basla";
            buttonBasla.UseVisualStyleBackColor = true;
            buttonBasla.Click += buttonBasla_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(0, 117);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(308, 184);
            listBox1.TabIndex = 2;
            // 
            // buttonDurdur
            // 
            buttonDurdur.Location = new Point(78, 88);
            buttonDurdur.Name = "buttonDurdur";
            buttonDurdur.Size = new Size(75, 23);
            buttonDurdur.TabIndex = 3;
            buttonDurdur.Text = "Durdur";
            buttonDurdur.UseVisualStyleBackColor = true;
            buttonDurdur.Click += buttonDurdur_Click;
            // 
            // buttonSifirla
            // 
            buttonSifirla.Location = new Point(156, 88);
            buttonSifirla.Name = "buttonSifirla";
            buttonSifirla.Size = new Size(75, 23);
            buttonSifirla.TabIndex = 4;
            buttonSifirla.Text = "Sifirla";
            buttonSifirla.UseVisualStyleBackColor = true;
            buttonSifirla.Click += buttonSifirla_Click;
            // 
            // buttonTur
            // 
            buttonTur.Location = new Point(233, 88);
            buttonTur.Name = "buttonTur";
            buttonTur.Size = new Size(75, 23);
            buttonTur.TabIndex = 5;
            buttonTur.Text = "Tur";
            buttonTur.UseVisualStyleBackColor = true;
            buttonTur.Click += buttonTur_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // FormMenu1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(308, 301);
            Controls.Add(buttonTur);
            Controls.Add(buttonSifirla);
            Controls.Add(buttonDurdur);
            Controls.Add(listBox1);
            Controls.Add(buttonBasla);
            Controls.Add(labelSayac);
            Name = "FormMenu1";
            Text = "FormMenu1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSayac;
        private Button buttonBasla;
        private ListBox listBox1;
        private Button buttonDurdur;
        private Button buttonSifirla;
        private Button buttonTur;
        private System.Windows.Forms.Timer timer1;
    }
}