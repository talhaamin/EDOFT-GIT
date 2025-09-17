using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using Utility;
using System.Linq;

namespace EdoftExpress
{
    public partial class frmManageUserDetail : EdoftExpress.frmTemplateDetail
    {
        DomainContext objContextD = new DomainContext(new ManageInstitute());
        public frmManageUserDetail()
        {
            InitializeComponent();
        }

        private void frmManageUserDetail_Load(object sender, EventArgs e)
        {
            MainWindow objForm = (MainWindow)this.ParentForm;
            EdoftExpress.Utility.GUIUtility.IsDetailOpen = 1;
            objForm.spltPanelMiddle.Panel2Collapsed = true;
           
                objForm.spltPanelMiddle.Panel2Collapsed = true;
                this.WindowState = FormWindowState.Maximized;
            
           
            btnMainBar.Text = "User";
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }




            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
                cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS);
                cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                cmbUserGroup.DataSource = objContext.Load(EntityMapper.Entities.USERGROUP, DomainMapper.GET_USERGROUPS);
                cmbUserGroup.DisplayMember = EntityMapper.UserGroup.NAME;
                cmbUserGroup.ValueMember = EntityMapper.UserGroup.USERGROUPID;
               

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                objContext = null;
            }


        }

        private void btnAddInstitute_Click(object sender, EventArgs e)
        {
           
              EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbInstitute.SelectedValue);
              Form objForm = new frmManageInstituteDetail();


            objForm.ShowDialog();
           
        }

        private void btnAddUserGroupName_Click(object sender, EventArgs e)
        {
            if (cmbInstitute.SelectedValue != null)
            {
                Form objForm = new frmManageUserGroupDetail();
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbUserGroup.SelectedValue);
                objForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please Add Institute First. ");
            }
            
          
        }

        private void frmManageUserDetail_FormClosing(object sender, FormClosingEventArgs e)
        {
           
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }
    }
}
