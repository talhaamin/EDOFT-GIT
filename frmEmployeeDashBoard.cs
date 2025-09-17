using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmEmployeeDashBoard : EdoftExpress.frmTemplateDetail
    {
        protected Form _Parent;
        protected string _FormName;
        Form objForm;
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
        public frmEmployeeDashBoard()
        {
            InitializeComponent();
        }

        private void frmEmployeeDashBoard_Load(object sender, EventArgs e)
        {
            objfrm.lblUpHeading.Text = "Employee";
            objfrm.penSubtask.Visible = true;
            objfrm.penSubtaskEmployee.BringToFront();
            objfrm.cmbFind.Items.Clear();
            //tlbDetail.Hide();
            objForm = new frmEmployeeDashBoard();
            _Parent = this.MdiParent;
            _FormName = this.Name;   
            btnMainBar.Text = "Employee";
            this.WindowState = FormWindowState.Maximized;
            EdoftExpress.Utility.GUIUtility.Box = 0;
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
         
        }

        private void btnDashEmployee_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashEmployee.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashEmployee_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashEmployee.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashJobType_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashJobType.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashJobType_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashJobType.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashJobTitle_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashJobTitle.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashJobTitle_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashJobTitle.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashLeaveType_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashLeaveType.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashLeaveType_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashLeaveType.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashBonusType_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashBonusType.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashBonusType_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashBonusType.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashTaxType_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashTaxType.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashTaxType_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashTaxType.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashAllowanceType_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashAllowanceType.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashAllowanceType_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashAllowanceType.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashDeductionType_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashDeductionType.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashDeductionType_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashDeductionType.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashAppraisalType_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashAppraisalType.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashAppraisalType_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashAppraisalType.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashEmpGeneral_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashEmpGeneral.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashEmpGeneral_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashEmpGeneral.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashEmpEducation_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashEmpEducation.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashEmpEducation_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashEmpEducation.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashEmpInterview_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashEmpInterview.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashEmpInterview_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashEmpInterview.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashEmpEmployment_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashEmpEmployment.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashEmpEmployment_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashEmpEmployment.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashEmpMedical_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashEmpMedical.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashEmpMedical_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashEmpMedical.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashEmpLeaveAccount_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashEmpLeaveAccount.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashEmpLeaveAccount_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashEmpLeaveAccount.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashEmpPerformance_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashEmpPerformance.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashEmpPerformance_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashEmpPerformance.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashEmpAttendance_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashEmpAttendance.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashEmpAttendance_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashEmpAttendance.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashEmpPayroll_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashEmpPayroll.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashEmpPayroll_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashEmpPayroll.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashEmployee_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Institute Name","Branch","Department","Room","Employee Code","First Name","Middle Name","Last Name","Father Name","Gender","CNIC","Phone No","Cell No","Email","Designation","Supervisor Name","Hire Date" }); 
            
        }

        private void btnDashEmpGeneral_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 0;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), _Parent, ref objForm);
            
        }

        private void btnDashEmpEducation_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 1;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), _Parent, ref objForm);
          
        }

        private void btnDashEmpInterview_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 2;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), _Parent, ref objForm);
            
        }

        private void btnDashEmpEmployment_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 3;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), _Parent, ref objForm);
        
        }

        private void btnDashEmpMedical_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 4;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), _Parent, ref objForm);
            
        }

        private void btnDashEmpLeaveAccount_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 5;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), _Parent, ref objForm);
            
            
        }

        private void btnDashEmpPerformance_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 6;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), _Parent, ref objForm);
            
        }

        private void btnDashEmpAttendance_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 7;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), _Parent, ref objForm);
            
        }

        private void btnDashEmpPayroll_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 8;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), _Parent, ref objForm);
           
        }

        private void btnDashJobType_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageJobTypeGrid), _Parent, ref objForm);
        }

        private void btnDashTaxType_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageTaxTypeGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Tax Type" }); 
        }

        private void btnDashAllowanceType_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAllowanceTypeGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Allowance Type" }); 
        }

        private void btnDashDeductionType_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageDeductionTypeGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Deduction Type" }); 
        }

        private void btnDashAppraisalType_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAppraisalTypeGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Appraisal Type" }); 
        }

        private void btnDashJobTitle_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageJobTitleGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Job Title" }); 
        }

        private void btnDashLeaveType_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageLeaveTypeGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Leave Type" }); 
        }

        private void btnDashBonusType_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBonusTypeGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Bonus Type" }); 
        }

        
    }
}
