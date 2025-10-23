using FR_GROUPS_ERP_DESKTOP.UI.Reports;
using FR_GROUPS_ERP_DESKTOP.DAL;
using FR_GROUPS_ERP_DESKTOP.MODEL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace FR_GROUPS_ERP_DESKTOP.UI.Forms
{
    public partial class frmDashboard : Form
    {
        public frmDashboard()
        {
            InitializeComponent();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            try
            {
                var empDal = new EmpDal();
                List<Emp> empList = empDal.GetAllEmployees();

                if (empList != null && empList.Count > 0)
                {
                    dgEmp.DataSource = empList;
                }
                else
                {
                    MessageBox.Show("No employee data found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employee data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
           frmReports frmReports = new frmReports();

            frmReports.Show();

            this.Hide();
        }
    }
}
