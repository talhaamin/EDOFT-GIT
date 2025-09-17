using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using Utility;


namespace EdoftExpress
{
    public partial class frmInstituteDashBoard : EdoftExpress.frmTemplateDetail
    {
        protected Form _Parent;
        protected string _FormName;
        Form objForm;
       // Form frm = new MainWindow();
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
        
        public frmInstituteDashBoard()
        {
            InitializeComponent();
        }

        private void frmInstituteDashBoard_Load(object sender, EventArgs e)
        {
            objfrm.spltPanelUpper.Panel1Collapsed = true;        
            btnMainBar.Text = "Institute";
            objfrm.lblUpHeading.Text = "Institute";
            objfrm.penSubtask.Visible = true;
            objfrm.penSubtaskInstitute.BringToFront();
            objForm = new frmInstituteDashBoard();
            this.WindowState = FormWindowState.Maximized;
             _Parent = this.MdiParent;
             _FormName = this.Name;
             //tlbDetail.Hide();
             MainWindow objForm1 = (MainWindow)this.ParentForm;
             objForm1.spltPanelMiddle.Panel2Collapsed = true;
         
            
            
        }

       

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashInstitute.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashInstitute.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashBranch.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashBranch.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

            
        private void button4_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashClass.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void button4_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashClass.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void button5_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashSection.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void button5_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashSection.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashInstitute_Click(object sender, EventArgs e)
        {
        
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageInstituteGrid), _Parent, ref objForm);
  
            objfrm.cmbFind.Items.AddRange(new object[] {
            "Institute Name",
            "Website",
            "Email",
            "Phone"});
        }

        private void btnDashBranch_Click(object sender, EventArgs e)
        {
           
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBranchGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Institute Name", "Branch Name" }); 
           
        }

        private void btnDashDepartment_Click(object sender, EventArgs e)
        {
         
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageDepartmentGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Institute Name","Branch Name","Department Name","Departmental Head" }); 
        }

        private void btnDashClass_Click(object sender, EventArgs e)
        {
           
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageClassGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Branch Name","Class" }); 
        }

        private void btnDashSection_Click(object sender, EventArgs e)
        {
         
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSectionGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Class","Section" }); 
                
        }

        private void btnDashSession_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashSession.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashSession_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashSession.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashSession_Click(object sender, EventArgs e)
        {
      
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSessionGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] {  "Session" }); 
        }

        private void btnDashBuilding_MouseEnter(object sender, EventArgs e)
        {
            this.btnDashBuilding.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDashBuilding_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashBuilding.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnFloor_MouseEnter(object sender, EventArgs e)
        {
            this.btnFloor.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnFloor_MouseLeave(object sender, EventArgs e)
        {
            this.btnFloor.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnRoom_MouseEnter(object sender, EventArgs e)
        {
            this.btnRoom.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnRoom_MouseLeave(object sender, EventArgs e)
        {
            this.btnRoom.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashBuilding_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBuildingsGrid), _Parent, ref objForm); 
        }

        private void btnFloor_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFloorGrid), _Parent, ref objForm); 
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageRoomGrid), _Parent, ref objForm); 
        }

        private void btnDashSubject_MouseEnter(object sender, EventArgs e)
        {

            this.btnDashSubject.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
      
        }

        private void btnDashSubject_MouseLeave(object sender, EventArgs e)
        {
            this.btnDashSubject.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDashSubject_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSubjectGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Subject" }); 
        }

        private void btnDepartment_MouseEnter(object sender, EventArgs e)
        {
            this.btnDepartment.BackgroundImage = global::EdoftExpress.Properties.Resources.orange;
        }

        private void btnDepartment_MouseLeave(object sender, EventArgs e)
        {
            this.btnDepartment.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue;
        }

        private void btnDepartment_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageDepartmentGrid), _Parent, ref objForm);
            objfrm.cmbFind.Items.AddRange(new object[] { "Department" }); 
        }

        }

       

       

       


    
}
