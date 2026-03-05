using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace SkillsInternational
{
    public partial class Form1 : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnClear;
        private Button btnExit;
        private Label lblTitle;
        private GroupBox grpLogin;
        private PictureBox picLogo;

        public Form1()
        {
            InitControls();
        }

        private void InitControls()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnClear = new Button();
            this.btnExit = new Button();
            this.lblTitle = new Label();
            this.grpLogin = new GroupBox();
            this.picLogo = new PictureBox();

            // Form Settings
            this.Text = "Login - Skills International";
            this.Size = new Size(450, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Logo PictureBox
            this.picLogo.Location = new Point(125, 20);
            this.picLogo.Size = new Size(200, 100);
            this.picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            
            // Load the embedded logo
            try
            {
                using (Stream stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("SkillsInternational.Logo.png"))
                {
                    if (stream != null)
                    {
                        this.picLogo.Image = Image.FromStream(stream);
                    }
                }
            }
            catch { }

            // Title Label
            this.lblTitle.Text = "Skills International";
            this.lblTitle.Font = new Font("Arial", 18, FontStyle.Bold);
            this.lblTitle.Location = new Point(105, 130);
            this.lblTitle.AutoSize = true;

            // Login GroupBox
            this.grpLogin.Text = "Login";
            this.grpLogin.Location = new Point(60, 170);
            this.grpLogin.Size = new Size(320, 160);

            // GroupBox Controls
            Label lblUser = new Label() { Text = "Username", Location = new Point(20, 40), AutoSize = true };
            this.txtUsername.Location = new Point(120, 38);
            this.txtUsername.Size = new Size(180, 20);

            Label lblPass = new Label() { Text = "Password", Location = new Point(20, 75), AutoSize = true };
            this.txtPassword.Location = new Point(120, 73);
            this.txtPassword.Size = new Size(125, 20);
            this.txtPassword.PasswordChar = '*';

            Button btnShowPass = new Button();
            btnShowPass.Text = "Show";
            btnShowPass.Location = new Point(250, 71);
            btnShowPass.Size = new Size(50, 24);
            btnShowPass.Click += (sender, e) =>
            {
                if (this.txtPassword.PasswordChar == '*')
                {
                    this.txtPassword.PasswordChar = '\0';
                    btnShowPass.Text = "Hide";
                }
                else
                {
                    this.txtPassword.PasswordChar = '*';
                    btnShowPass.Text = "Show";
                }
            };

            this.btnClear.Text = "Clear";
            this.btnClear.Location = new Point(30, 120);
            this.btnClear.Size = new Size(80, 25);
            this.btnClear.Click += BtnClear_Click;

            this.btnLogin.Text = "Login";
            this.btnLogin.Location = new Point(210, 120);
            this.btnLogin.Size = new Size(80, 25);
            this.btnLogin.Click += BtnLogin_Click;

            // Add controls to GroupBox
            this.grpLogin.Controls.Add(lblUser);
            this.grpLogin.Controls.Add(this.txtUsername);
            this.grpLogin.Controls.Add(lblPass);
            this.grpLogin.Controls.Add(this.txtPassword);
            this.grpLogin.Controls.Add(btnShowPass);
            this.grpLogin.Controls.Add(this.btnClear);
            this.grpLogin.Controls.Add(this.btnLogin);

            // Exit Button
            this.btnExit.Text = "Exit";
            this.btnExit.Location = new Point(10, 380);
            this.btnExit.Size = new Size(70, 25);
            this.btnExit.Click += BtnExit_Click;

            // Add all controls to Form
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpLogin);
            this.Controls.Add(this.btnExit);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtUsername.Focus();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Are you sure, Do you really want to exit...?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "Admin" && password == "Skills@123")
            {
                Form2 frm2 = new Form2();
                frm2.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Login Credentials, Please check Username and Password and try again", "Invalid Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BtnClear_Click(null, null);
            }
        }
    }
}
