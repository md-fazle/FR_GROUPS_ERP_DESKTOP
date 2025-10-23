using FR_GROUPS_ERP_DESKTOP.DAL;
using FR_GROUPS_ERP_DESKTOP.MODEL;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FR_GROUPS_ERP_DESKTOP.UI.Reports
{
    public partial class frmReports : Form
    {
        private ReportViewer reportViewer1;

        public frmReports()
        {
            InitializeComponent();

            // Initialize ReportViewer
            reportViewer1 = new ReportViewer
            {
                Dock = DockStyle.Fill,
                ProcessingMode = ProcessingMode.Local
            };

            this.Controls.Add(reportViewer1);
            this.Load += frmReports_Load;
        }

        private void frmReports_Load(object sender, EventArgs e)
        {
            try
            {
                var report = new EmpDal();
                List<Emp> empList = report.GetAllEmployees();

                if (empList == null || empList.Count == 0)
                {
                    MessageBox.Show("No employee data found.");
                    return;
                }

                string reportPath = @"F:\FR_Groups_Project\FR_GROUPS_ERP_DESKTOP\FR_GROUPS_ERP_DESKTOP\UI\Reports\EmpReport.rdlc";
                if (!System.IO.File.Exists(reportPath))
                {
                    MessageBox.Show("Report not found: " + reportPath);
                    return;
                }

                reportViewer1.LocalReport.ReportPath = reportPath;
                reportViewer1.LocalReport.DataSources.Clear();

                ReportDataSource rds = new ReportDataSource("FrDataSet", empList);
                reportViewer1.LocalReport.DataSources.Add(rds);

                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

    }
}
