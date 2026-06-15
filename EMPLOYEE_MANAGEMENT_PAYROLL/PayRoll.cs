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
    public partial class PayRoll : Form
    {
        public PayRoll()
        {
            InitializeComponent();
        }

        private void PayRoll_Load(object sender, EventArgs e)
        {
            ShowData();
        }
        void ShowData()
        {
            string dbConnection = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=EmployeeManagement_DB;Integrated Security=True;Trust Server Certificate=True";
            using (SqlConnection con = new SqlConnection(dbConnection))
            {
                string querry = "select EmpID,EmpName,EmpSalary as basic,EmpSalary *0.20 as HRA,EmpSalary * 0.10 as DA,EmpSalary+ (EmpSalary*0.20)+ (EmpSalary*0.10) as GrossSalary,(EmpSalary+ (EmpSalary*0.20)+(EmpSalary*0.10)) *0.05 as Tax,(EmpSalary+(EmpSalary*0.20)+(EmpSalary*0.10)) - ((EmpSalary+ (EmpSalary*0.20)+(EmpSalary*0.10))*0.05) as NetSalary from Emp_table";
                using (SqlCommand cmd = new SqlCommand(querry, con))
                {               
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    dataGridView1.Columns["HRA"].Visible = false;
                    dataGridView1.Columns["DA"].Visible = false;

                    dataGridView1.Columns["EmpID"].HeaderText = "ID";
                    dataGridView1.Columns["EmpName"].HeaderText = "Name";
                    dataGridView1.Columns["Basic"].HeaderText = "Salary";
                    dataGridView1.Columns["HRA"].HeaderText = "HRA";
                    dataGridView1.Columns["DA"].HeaderText = "DA";
                    dataGridView1.Columns["GrossSalary"].HeaderText = "Gross Salary";
                    dataGridView1.Columns["Tax"].HeaderText = "Tax";
                    dataGridView1.Columns["NetSalary"].HeaderText = "Net Salary";

                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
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

       

       
    }
}
