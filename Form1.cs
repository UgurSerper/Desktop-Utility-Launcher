namespace H13fenasallite
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void FormGetir(Form frm)
        {
            panelIcerik.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            panelIcerik.Controls.Add(frm);
            frm.Show();
        }

        private void buttonMenu1_Click(object sender, EventArgs e)
        {
            FormMenu1 frm1 = new FormMenu1();
            FormGetir(frm1);
        }

        private void buttonMenu2_Click(object sender, EventArgs e)
        {
            FormMenu2 frm2 = new FormMenu2();
            FormGetir(frm2);
        }

        private void buttonMenu3_Click(object sender, EventArgs e)
        {
            FormMenu3 frm3 = new FormMenu3();
            FormGetir(frm3);
        }

        private void buttonMenu4_Click(object sender, EventArgs e)
        {
            FormMenu4 frm4 = new FormMenu4();
            FormGetir(frm4);
        }
    }
}
