using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMPLOYEE_MANAGEMENT_PAYROLL
{
    public partial class UpdateEmployee : Form
    {
        int empId;
        public UpdateEmployee()
        {
            InitializeComponent();
        }
        public UpdateEmployee(int id)
        {

            InitializeComponent();
            empId = id;

            LoadEmpData();

        }
        private void UpdateEmployee_Load(object sender, EventArgs e)
        {
            textBox2.Visible = false;
            textBox3.Visible = false;
            textBox4.Visible = false;
            textBox5.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
            button8.Visible = false;
        }

        void LoadEmpData()
        {
            string dbConnection = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=EmployeeManagement_DB;Integrated Security=True;Trust Server Certificate=True";

            using (SqlConnection con = new SqlConnection(dbConnection))
            {
                con.Open();

                string querry = "Select *from Emp_table where EmpID =@id";

                SqlCommand cmd = new SqlCommand(querry, con);
                cmd.Parameters.AddWithValue("@id", empId);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    MessageBox.Show("Employee Found");
                    textBox2.Text = reader["EmpName"].ToString();
                    textBox3.Text = reader["EmpAge"].ToString();
                    textBox4.Text = reader["EmpSalary"].ToString();
                    textBox5.Text = reader["EmpDepartment"].ToString();
                    textBox2.Visible = true;
                    textBox3.Visible = true;
                    textBox4.Visible = true;
                    textBox5.Visible = true;
                    label4.Visible = true;
                    label5.Visible = true;
                    label6.Visible = true;
                    label7.Visible = true;
                    button8.Visible = true;
                    button7.Enabled = false;
                    button8.Enabled = true;
                }
                else
                {
                    MessageBox.Show("No Employee Found!", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox1.Clear();
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out empId))
            {
                LoadEmpData();
            }
            else
            {
                MessageBox.Show("Enter Valid Id");
            }
        }


        private void button8_Click(object sender, EventArgs e)
        {
            string dbConnection = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=EmployeeManagement_DB;Integrated Security=True;Trust Server Certificate=True";
            using (SqlConnection con = new SqlConnection(dbConnection))
            {

                con.Open();

                string querry = "update Emp_table set EmpName=@name, EmpAge=@age, EmpSalary=@salary, EmpDepartment=@department where EmpID=@id";

                SqlCommand cmd = new SqlCommand(querry, con);

                cmd.Parameters.AddWithValue("@name", textBox2.Text);
                cmd.Parameters.AddWithValue("@age", textBox3.Text);
                cmd.Parameters.AddWithValue("@salary", textBox4.Text);
                cmd.Parameters.AddWithValue("@department", textBox5.Text);
                cmd.Parameters.AddWithValue("@id", empId);


                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Employee Updated Successfully!");
                    button7.Enabled = true;
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    textBox4.Clear();
                    textBox5.Clear();
                }
                else
                {
                    MessageBox.Show("Update Failed!");
                }
            }
        }

        private void button8_MouseEnter(object sender, EventArgs e)
        {
            button8.BackColor = ColorTranslator.FromHtml("#27AE60");
            button8.ForeColor = Color.White;
        }

        private void button8_MouseLeave(object sender, EventArgs e)
        {
            button8.BackColor = ColorTranslator.FromHtml("#2ECC71");
            button8.ForeColor = Color.Black;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainMenu f1 = new MainMenu();
            f1.Show();
            this.Hide();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.Blue;
            button1.ForeColor = Color.White;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = Color.Gold;
            button1.ForeColor = Color.Black;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddEmployee f2 = new AddEmployee();
            f2.Show();
            this.Hide();
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            button2.BackColor = Color.Blue;
            button2.ForeColor = Color.White;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.BackColor = Color.Gold;
            button2.ForeColor = Color.Black;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ViewEmployee f3 = new ViewEmployee();
            f3.Show();
            this.Hide();
        }
        private void button3_MouseEnter(object sender, EventArgs e)
        {
            button3.BackColor = Color.Blue;
            button3.ForeColor = Color.White;
        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {
            button3.BackColor = Color.Gold;
            button3.ForeColor = Color.Black;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            UpdateEmployee f4 = new UpdateEmployee();
            f4.Show();
            this.Hide();
        }

        private void button4_MouseEnter(object sender, EventArgs e)
        {
            button4.BackColor = Color.Blue;
            button4.ForeColor = Color.White;
        }

        private void button4_MouseLeave(object sender, EventArgs e)
        {
            button4.BackColor = Color.Gold;
            button4.ForeColor = Color.Black;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DeleteEmployee f5 = new DeleteEmployee();
            f5.Show();
            this.Hide();
        }

        private void button5_MouseEnter(object sender, EventArgs e)
        {
            button5.BackColor = Color.Blue;
            button5.ForeColor = Color.White;
        }

        private void button5_MouseLeave(object sender, EventArgs e)
        {
            button5.BackColor = Color.Gold;
            button5.ForeColor = Color.Black;
        }
        private void button6_Click(object sender, EventArgs e)
        {
            PayRoll f6 = new PayRoll();
            f6.Show();
            this.Hide();
        }

        private void button6_MouseEnter(object sender, EventArgs e)
        {
            button6.BackColor = Color.Blue;
            button6.ForeColor = Color.White;
        }

        private void button6_MouseLeave(object sender, EventArgs e)
        {
            button6.BackColor = Color.Gold;
            button6.ForeColor = Color.Black;
        }

       
        private void button7_MouseEnter(object sender, EventArgs e)
        {
            button7.BackColor = Color.FromArgb(41, 128, 185);
            button7.ForeColor = Color.White;
        }

        private void button7_MouseLeave(object sender, EventArgs e)
        {
            button7.BackColor = Color.FromArgb(52, 152, 219);
            button7.ForeColor = Color.Black;
        }

    }
}
