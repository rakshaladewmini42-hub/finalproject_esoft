using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Data;

namespace SkillsInternational
{
    public partial class Form2 : Form
    {
        private SqlConnection con = new SqlConnection(Program.ConnectionString);
        
        private GroupBox grpStudentReg, grpBasic, grpContact, grpParent;
        private ComboBox cmbRegNo;
        private TextBox txtFirstName, txtLastName, txtAddress, txtEmail, txtParentName, txtNic;
        private TextBox txtMobile, txtHome, txtContactNo;
        private RadioButton rdbMale, rdbFemale;
        private DateTimePicker dtpDob;
        private Button btnRegister, btnUpdate, btnClear, btnDelete;
        private LinkLabel lnkLogout, lnkExit;

        public Form2()
        {
            InitControls();
        }

        private void InitControls()
        {
            this.Text = "Skills International - Student Registration";
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosed += Form2_FormClosed;

            grpStudentReg = new GroupBox { Text = "Student Registration", Location = new Point(20, 40), Size = new Size(440, 460) };
            grpBasic = new GroupBox { Text = "Basic Details", Location = new Point(20, 50), Size = new Size(400, 130) };
            grpContact = new GroupBox { Text = "Contact Details", Location = new Point(20, 190), Size = new Size(400, 130) };
            grpParent = new GroupBox { Text = "Parent Details", Location = new Point(20, 330), Size = new Size(400, 90) };

            lnkLogout = new LinkLabel { Text = "Logout", Location = new Point(20, 15), AutoSize = true };
            lnkLogout.Click += LnkLogout_Click;
            lnkExit = new LinkLabel { Text = "Exit", Location = new Point(420, 520), AutoSize = true };
            lnkExit.Click += LnkExit_Click;
            Label lblMainTitle = new Label { Text = "Skills International", Font = new Font("Arial", 16, FontStyle.Bold), Location = new Point(140, 10), AutoSize = true };

            Label lblRegNo = new Label { Text = "Reg No", Location = new Point(20, 25), AutoSize = true };
            cmbRegNo = new ComboBox { Location = new Point(120, 22), Size = new Size(150, 20) };
            cmbRegNo.SelectedIndexChanged += CmbRegNo_SelectedIndexChanged;

            Label lblFName = new Label { Text = "First Name", Location = new Point(10, 20), AutoSize = true };
            txtFirstName = new TextBox { Location = new Point(100, 18), Size = new Size(250, 20) };
            
            Label lblLName = new Label { Text = "Last Name", Location = new Point(10, 45), AutoSize = true };
            txtLastName = new TextBox { Location = new Point(100, 43), Size = new Size(250, 20) };
            
            Label lblDob = new Label { Text = "Date of Birth", Location = new Point(10, 70), AutoSize = true };
            dtpDob = new DateTimePicker { Location = new Point(100, 68), Size = new Size(150, 20), Format = DateTimePickerFormat.Short };
            
            Label lblGender = new Label { Text = "Gender", Location = new Point(10, 95), AutoSize = true };
            rdbMale = new RadioButton { Text = "Male", Location = new Point(100, 93), Size = new Size(60, 20) };
            rdbFemale = new RadioButton { Text = "Female", Location = new Point(170, 93), Size = new Size(70, 20) };

            grpBasic.Controls.AddRange(new Control[] { lblFName, txtFirstName, lblLName, txtLastName, lblDob, dtpDob, lblGender, rdbMale, rdbFemale });

            Label lblAddress = new Label { Text = "Address", Location = new Point(10, 20), AutoSize = true };
            txtAddress = new TextBox { Location = new Point(100, 18), Size = new Size(250, 40), Multiline = true };
            
            Label lblEmail = new Label { Text = "Email", Location = new Point(10, 65), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(100, 63), Size = new Size(250, 20) };
            
            Label lblMobile = new Label { Text = "Mobile Phone", Location = new Point(10, 90), AutoSize = true };
            txtMobile = new TextBox { Location = new Point(100, 88), Size = new Size(100, 20) };
            Label lblHome = new Label { Text = "Home Phone", Location = new Point(210, 90), AutoSize = true };
            txtHome = new TextBox { Location = new Point(290, 88), Size = new Size(100, 20) };

            grpContact.Controls.AddRange(new Control[] { lblAddress, txtAddress, lblEmail, txtEmail, lblMobile, txtMobile, lblHome, txtHome });

            Label lblPName = new Label { Text = "Parent Name", Location = new Point(10, 20), AutoSize = true };
            txtParentName = new TextBox { Location = new Point(100, 18), Size = new Size(250, 20) };
            
            Label lblNic = new Label { Text = "NIC", Location = new Point(10, 45), AutoSize = true };
            txtNic = new TextBox { Location = new Point(100, 43), Size = new Size(100, 20) };
            
            Label lblCNo = new Label { Text = "Contact No", Location = new Point(210, 45), AutoSize = true };
            txtContactNo = new TextBox { Location = new Point(290, 43), Size = new Size(100, 20) };

            grpParent.Controls.AddRange(new Control[] { lblPName, txtParentName, lblNic, txtNic, lblCNo, txtContactNo });

            btnRegister = new Button { Text = "Register", Location = new Point(20, 430) };
            btnRegister.Click += BtnRegister_Click;
            btnUpdate = new Button { Text = "Update", Location = new Point(100, 430) };
            btnUpdate.Click += BtnUpdate_Click;
            btnClear = new Button { Text = "Clear", Location = new Point(260, 430) };
            btnClear.Click += BtnClear_Click;
            btnDelete = new Button { Text = "Delete", Location = new Point(340, 430) };
            btnDelete.Click += BtnDelete_Click;

            grpStudentReg.Controls.AddRange(new Control[] { lblRegNo, cmbRegNo, grpBasic, grpContact, grpParent, btnRegister, btnUpdate, btnClear, btnDelete });
            
            this.Controls.AddRange(new Control[] { lnkLogout, lnkExit, lblMainTitle, grpStudentReg });

            LoadRegNos();
        }

        private void LoadRegNos()
        {
            try
            {
                cmbRegNo.Items.Clear();
                if (con.State == ConnectionState.Closed) con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT regNo FROM Registration", con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read()) cmbRegNo.Items.Add(dr[0].ToString());
                }
                con.Close();
            }
            catch (Exception ex)
            {
                // Ignore load error initially
                Console.WriteLine(ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        private void CmbRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRegNo.SelectedItem == null) return;
            try
            {
                if (con.State == ConnectionState.Closed) con.Open();
                using (SqlCommand cmd = new SqlCommand($"SELECT * FROM Registration WHERE regNo = {(string)cmbRegNo.SelectedItem}", con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        txtFirstName.Text = dr["firstName"].ToString();
                        txtLastName.Text = dr["lastName"].ToString();
                        dtpDob.Value = Convert.ToDateTime(dr["dateOfBirth"]);
                        if (dr["gender"].ToString() == "Male") rdbMale.Checked = true; else rdbFemale.Checked = true;
                        txtAddress.Text = dr["address"].ToString();
                        txtEmail.Text = dr["email"].ToString();
                        txtMobile.Text = dr["mobilePhone"].ToString();
                        txtHome.Text = dr["homePhone"].ToString();
                        txtParentName.Text = dr["parentName"].ToString();
                        txtNic.Text = dr["nic"].ToString();
                        txtContactNo.Text = dr["contactNo"].ToString();
                    }
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string gender = rdbMale.Checked ? "Male" : "Female";
                string query = $"INSERT INTO Registration (regNo, firstName, lastName, dateOfBirth, gender, address, email, mobilePhone, homePhone, parentName, nic, contactNo) VALUES ({cmbRegNo.Text}, '{txtFirstName.Text}', '{txtLastName.Text}', '{dtpDob.Value.ToString("yyyy-MM-dd")}', '{gender}', '{txtAddress.Text}', '{txtEmail.Text}', {txtMobile.Text}, {txtHome.Text}, '{txtParentName.Text}', '{txtNic.Text}', {txtContactNo.Text})";
                
                if (con.State == ConnectionState.Closed) con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.ExecuteNonQuery();
                }
                con.Close();
                
                MessageBox.Show("Record Added Successfully", "Register Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRegNos();
                BtnClear_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string gender = rdbMale.Checked ? "Male" : "Female";
                string query = $"UPDATE Registration SET firstName='{txtFirstName.Text}', lastName='{txtLastName.Text}', dateOfBirth='{dtpDob.Value.ToString("yyyy-MM-dd")}', gender='{gender}', address='{txtAddress.Text}', email='{txtEmail.Text}', mobilePhone={txtMobile.Text}, homePhone={txtHome.Text}, parentName='{txtParentName.Text}', nic='{txtNic.Text}', contactNo={txtContactNo.Text} WHERE regNo={cmbRegNo.Text}";
                
                if (con.State == ConnectionState.Closed) con.Open();
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.ExecuteNonQuery();
                }
                con.Close();
                
                MessageBox.Show("Record Updated Successfully", "Update Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BtnClear_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Are you sure, Do you really want to Delete this Record...?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                try
                {
                    if (con.State == ConnectionState.Closed) con.Open();
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM Registration WHERE regNo={cmbRegNo.Text}", con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();

                    MessageBox.Show("Record Deleted Successfully", "Delete Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRegNos();
                    BtnClear_Click(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    if (con.State == ConnectionState.Open) con.Close();
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            cmbRegNo.Text = "";
            txtFirstName.Text = "";
            txtLastName.Text = "";
            dtpDob.Value = DateTime.Now;
            rdbMale.Checked = false; rdbFemale.Checked = false;
            txtAddress.Text = "";
            txtEmail.Text = "";
            txtMobile.Text = "";
            txtHome.Text = "";
            txtParentName.Text = "";
            txtNic.Text = "";
            txtContactNo.Text = "";
        }

        private void LnkLogout_Click(object sender, EventArgs e)
        {
            Form1 frm1 = new Form1();
            frm1.Show();
            this.Hide();
        }

        private void LnkExit_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Are you sure, Do you really want to exit...?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
