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
    public partial class frmManageStudentGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageStudentGrid()
        {
            InitializeComponent();
        }

        private void frmManageStudentGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 9;
            MainWindow objForm = (MainWindow)this.ParentForm;
            objForm.spltPanelUpper.Panel1Collapsed = false;
            objForm.spltPanelMiddle.Panel2Collapsed = false;
            btnMainBar.Text = "Student";
            _Parent = this.MdiParent;
            _FormName = this.Name;
            DomainContext objContext = new DomainContext(new ManageStudent());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILES);
            grdMain.Columns[3].Width = 55;
            grdMain.Columns[4].Width = 55;
            grdMain.Columns[5].Width = 55;
            grdMain.Columns[6].Width = 55;
            grdMain.Columns[7].Width = 150;
            grdMain.Columns[8].Width = 150;
            grdMain.Columns[9].Width = 150;
            
            grdMain.Columns[0].Visible = false;
            grdMain.Columns[12].Visible = false;
            grdMain.Columns[13].Visible = false;
            grdMain.Columns[14].Visible = false;
            grdMain.Columns[15].Visible = false;
            this.ParentForm.Tag = "               ---Select One---     ,Institute Name,Branch,G.R No,Roll No,Class,Section,Admission Date,Registration Date,First Name,Middle Name,Last Name,Father Name,Gender,CNIC,Phone No,Cell No,Email,Date of Birth";

            objForm.cmbFind.Items.Clear();
            objForm.cmbFind.Items.Add("               ---Select One---     ");
            objForm.cmbFind.Items.Add("Institute Name");
            objForm.cmbFind.Items.Add("Branch Name");
            objForm.cmbFind.Items.Add("G.R No");
            objForm.cmbFind.Items.Add("Roll No");
            objForm.cmbFind.Items.Add("Class");
            objForm.cmbFind.Items.Add("Section");
            objForm.cmbFind.Items.Add("Admission Date");
            objForm.cmbFind.Items.Add("Registration Date");
            objForm.cmbFind.Items.Add("First Name");
            objForm.cmbFind.Items.Add("Middle Name");
            objForm.cmbFind.Items.Add("Last Name");
            objForm.cmbFind.Items.Add("Father Name");
            objForm.cmbFind.Items.Add("Gender");
            objForm.cmbFind.Items.Add("CNIC");
            objForm.cmbFind.Items.Add("Phone No");
            objForm.cmbFind.Items.Add("Cell No");
            objForm.cmbFind.Items.Add("Email");
            objForm.cmbFind.Items.Add("Date of Birth");
            objForm.cmbFind.SelectedIndex = 0;
            if (grdMain.RowCount > 0)
            {
                EdoftExpress.GlobalVariabel.MaxGRNO = grdMain[14, 0].Value.ConvertDecimal();
                EdoftExpress.GlobalVariabel.MaxRollNo = grdMain[12, 0].Value.ConvertDecimal();
            }
            this.WindowState = FormWindowState.Maximized;

        }

        private void frmManageStudentGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
            objForm1.penDateFind.Visible = false;
        }
    }
}
