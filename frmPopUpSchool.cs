using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Xml.Linq;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using DataLayer;
using Utility;


namespace EdoftExpress
{

    public partial class frmPopUpSchool : Form
    {
        Form _Parent;
        Form objForm;
        int SchoolId;
        int BranchId;

        public frmPopUpSchool()
        {
            InitializeComponent();
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            //frmMain objfrmMain = (frmMain)Application.OpenForms["frmMain"];
            //GUIUtility.FromToGrid(objfrmMain.grdFromSchool, objfrmMain.grdToSchool);
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmPopUpSchool_Load(object sender, EventArgs e)
        {
            _Parent = _Parent = this.MdiParent;
            objForm = new frmPopUpSchool();
            cmbShift.SelectedIndex = 0;
            BindCombo();
            if (cmbInstitute.Items.Count > 0)
            {
                cmbInstitute.SelectedIndex = 0;
            }
        }

        public void BindCombo()
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            cmbInstitute.DisplayMember = EntityMapper.School.NAME;
            cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;

            try
            {
                cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);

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



        private void btnDoneSchoolInitial_Click(object sender, EventArgs e)
        {
          
            if (cmbSession.Items.Count > 0)
            {
                 int iRow = 0; 
                DomainContext objContext = new DomainContext(new ManageInstitute());
                DALDataContext objDal = new DALDataContext();
                try
                {
                    var _Result2 = from oD in objDal.TimetableSetups
                    where (oD.SessionId == Convert.ToInt32(cmbSession.SelectedValue)) && (oD.Shift == cmbShift.Text)
                    select new { oD.TimetableSetupId };
                    foreach (var objTim1 in _Result2)
                    {
                        iRow = objTim1.TimetableSetupId;
                    }



                   
                   
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbBranch.SelectedValue);
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intSessionId = cmbSession.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.strShift = cmbShift.Text;
                GlobalVariabel.Institute = cmbInstitute.Text;
                GlobalVariabel.Branch = cmbBranch.Text;
                GlobalVariabel.Shift = cmbShift.Text;
                GlobalVariabel.Session = cmbSession.Text;
                if (iRow > 0)
                {
                    GlobalVariabel.iTimetableSetupId = iRow;
                }
                else
                {
                    GlobalVariabel.iTimetableSetupId = 0;
                }
                GlobalVariabel.ShowTimetable = true;
                EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmMainTimetable),_Parent, ref objForm);
                this.Close();
            }
            else
            {
                MessageBox.Show("Select Session.");
            }


        }

        private void cmbInstitute_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbInstitute.Items.Count > 0)
            {

                DomainContext objContext = new DomainContext(new ManageInstitute());
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;

                try
                {


                    objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute.SelectedValue);
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);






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
        }

        private void btnAddInstitute_Click(object sender, EventArgs e)
        {


           
                EdoftExpress.GlobalVariabel.SelectedRowId =Convert.ToInt32(cmbInstitute.SelectedValue);
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();

            frmManageInstituteDetail objForm = new frmManageInstituteDetail();
            objForm.btnDelete.Visible = false;
            objForm.btnSaveandNew.Visible = false;
            objForm.ShowDialog();

            if (EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue != 0)
            {




                BindCombo();

                cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
            }


        }

        private void btnAddBranch_Click(object sender, EventArgs e)
        {
            if (cmbInstitute.SelectedValue != null)
            {
                if (cmbInstitute.ValueMember != null)
                {
                    MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = Convert.ToInt32(cmbBranch.SelectedValue);
                    EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbBranch.SelectedValue);
                    frmManageBranchDetail objForm = new frmManageBranchDetail();
                    EdoftExpress.Utility.GUIUtility.cmbEnable = 1;
                    objForm.ShowDialog();
                    EdoftExpress.Utility.GUIUtility.cmbEnable = 0;
                    if (EdoftExpress.Utility.GUIUtility.intBranchSelectedValue != 0)
                    {


                        BindCombo();

                        cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                        cmbBranch.SelectedValue = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;

                    }
                    else
                    {

                        cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                        BindCombo();

                    }
                }

            }
            else
            {
                MessageBox.Show("Add Institute ...");
            }
        }

        private void cmbBranch_SelectedValueChanged(object sender, EventArgs e)
        {

            if (cmbBranch.Items.Count > 0)
            {

                DomainContext objContext = new DomainContext(new ManageInstitute());
                cmbSession.DisplayMember = EntityMapper.Session.DESCRIPTION;
                cmbSession.ValueMember = EntityMapper.Session.SESSIONID;

                try
                {
                    objContext.AddField(EntityMapper.Session.BRANCHID, cmbBranch.SelectedValue);
                    cmbSession.DataSource = objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_BRANCHID);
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
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            GlobalVariabel.ShowTimetable = false;
            this.Close();
        }





    }
}
