using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DomainLayer;
using DataLayer;
using Utility;
using System.Collections;


namespace EdoftExpress
{
    public partial class frmManageFeesScheduleDetail : EdoftExpress.frmTemplateDetail
    {
        int SchoolId = -1;
        int BranchId=-1;
        int ClassId=-1;
        int FeesTypeId;
        int Saved = 0;
        int SaveCloseFlag = 0;
        int SaveAndClose = 0;
        int SelectedRow;
        int iRowCount;
        bool AllowLoad = false;
        private DataTable dtFeesScheduleDetail;
        private DomainContext objContextGrid;
        DomainContext objContextD = new DomainContext(new ManageInstitute());

        public frmManageFeesScheduleDetail()
        {
            InitializeComponent();
        }

        private void frmManageFeesScheduleDetail_Load(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageFees());

            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
          //    DataRow objRow;

            objForm1.spltPanelUpper.Panel1Collapsed = true;
            btnMainBar.Text = "Fee Schedule";
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }


            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {

                txtId.Text =Convert.ToString(GlobalVariabel.SelectedRowId);
                try
                {

                    objContext.AddField(EntityMapper.FeesSchedule.FEESSCHEDULEID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objContext.Load(EntityMapper.Entities.FEESSCHEDULE, DomainMapper.GET_FEESSCHEDULE_BY_ID);
                    objContextD = objContext;
                    SchoolId = objContext.BusinessObject.DataList[0].ConvertFeesSchedule().SchoolId.ConvertInteger();
                    BranchId = objContext.BusinessObject.DataList[0].ConvertFeesSchedule().BranchId.ConvertInteger();
                    ClassId = objContext.BusinessObject.DataList[0].ConvertFeesSchedule().ClassId.ConvertInteger();
                    numericUpDownYear.Value = objContext.BusinessObject.DataList[0].ConvertFeesSchedule().Year.ConvertInteger();
                   // txtId.Text = objContext.BusinessObject.DataList[0].ConvertFeesSchedule().FeesScheduleId.ToString();



                    objContextGrid = new DomainContext(new ManageFees());
                    objContextGrid.AddField(EntityMapper.FeesScheduleDetail.FEESSCHEDULEID, GlobalVariabel.SelectedRowId);

                    dtFeesScheduleDetail=EdoftExpress.Utility.Converter.ConvertIlistToDataTable(objContextGrid.Load(EntityMapper.Entities.FEESSCHEDULEDETAIL, DomainMapper.GET_FEESSCHEDULEDETAIL_BY_FEESSCHEDULE_ID));
                    grdFeesScheduleDetail.DataSource = dtFeesScheduleDetail;
                    if (grdFeesScheduleDetail.RowCount == 0)
                    {
                        cmbMonth.SelectedIndex = (DateTime.Today.Month - 1);
                        numericUpDownYear.Maximum = DateTime.Today.Year;
                        numericUpDownYear.Value = DateTime.Today.Year;
                    }

                   // grdFeesScheduleDetail.DataSource = objContextGrid.Load(EntityMapper.Entities.FEESSCHEDULEDETAIL, DomainMapper.GET_FEESSCHEDULEDETAIL_BY_FEESSCHEDULE_ID);
                    //dtFeesScheduleDetail.Rows.Add();
                    //EdoftExpress.Utility.Converter.ConvertIlistToDataTable(objContextGrid.Load(EntityMapper.Entities.FEESSCHEDULEDETAIL, DomainMapper.GET_FEESSCHEDULEDETAIL_BY_FEESSCHEDULE_ID));



                 if (grdFeesScheduleDetail.RowCount > 0)
                 {
                     grdFeesScheduleDetail.Columns[2].Visible = false;
                     grdFeesScheduleDetail.Columns[3].Visible = false;
                     grdFeesScheduleDetail.Columns[4].Visible = false;
                     grdFeesScheduleDetail.Columns[5].Visible = false;
                     grdFeesScheduleDetail.Columns[6].Visible = false;
                     grdFeesScheduleDetail.Columns[7].Visible = false;
                     grdFeesScheduleDetail.Columns[8].Visible = false;
                     grdFeesScheduleDetail.Columns[9].Visible = false;
                     grdFeesScheduleDetail.Columns[11].Visible = false;
                     grdFeesScheduleDetail.Columns[10].Width = 205;
                     grdFeesScheduleDetail.Columns[12].Width = 205;
                     grdFeesScheduleDetail.Columns[13].Width = 205;
                   

                     btnAddFeesSchedule.Text = "Edit";

                 }


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                finally
                {
                    objContext = null;
                }

            }
            else
            {
                cmbMonth.SelectedIndex = (DateTime.Today.Month - 1);
                numericUpDownYear.Maximum = DateTime.Today.Year;
                numericUpDownYear.Value = DateTime.Today.Year;


                btnSaveNew.Enabled = false;  //In "New" case
                btnDelete.Enabled = false;   //In New case 
            }
            Saved = 1;
            BindCombo();
            AllowLoad = true;
            if (EdoftExpress.Utility.GUIUtility.cmbEnable == 1)
            {

                cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;

            }



        }

        public void BindCombo()
        {
            DomainContext objContext = new DomainContext(new ManageFees());
            try
            {
                cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;
                cmbClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                
                if (txtId.Text == "-1")
                {
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);

                    if (cmbInstitute.Items.Count > 0)
                    {
                        
                       
                        if (SchoolId != -1)
                        {
                            cmbInstitute.SelectedValue = SchoolId;
                        }
                        objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute.SelectedValue);
                        cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);


                        if (cmbBranch.Items.Count > 0)
                        {
                            
                           
                            if (BranchId != -1)
                            {
                                cmbBranch.SelectedValue = BranchId;
                            }
                            objContext.AddField(EntityMapper.Building.BRANCHID, cmbBranch.SelectedValue);
                            cmbClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);

                            if (cmbClass.Items.Count > 0)
                            {
                                if (ClassId != -1)
                                {
                                    cmbClass.SelectedValue = ClassId;
                                }

                                objContext.AddField(EntityMapper.FeesType.CLASSId, cmbClass.SelectedValue);
                                cmbFeesType.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID1);

                                if (cmbFeesType.Items.Count > 0)
                                {
                                   
                                    cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID;
                                    cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
                                }
                            }


                        }
                    }
                }
                else
                {
                    // objContext.AddField(EntityMapper.School.SCHOOLID, SchoolId);
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    
                    if (cmbInstitute.Items.Count > 0)
                    {
                 
                       if(SchoolId != -1)
                        {
                        cmbInstitute.SelectedValue = SchoolId;
                        }
                        objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute.SelectedValue);
                        cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);

                         if (cmbBranch.Items.Count > 0)
                        {
                            
                          
                            if (BranchId != -1)
                            {
                                cmbBranch.SelectedValue = BranchId;
                            }
                            objContext.AddField(EntityMapper.Building.BRANCHID, cmbBranch.SelectedValue);
                            cmbClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);

                            if (cmbClass.Items.Count > 0)
                            {
                                
                             

                                if (ClassId != -1)
                                {
                                    cmbClass.SelectedValue = ClassId;
                                }
                                objContext.AddField(EntityMapper.FeesType.CLASSId, cmbClass.SelectedValue);
                                cmbFeesType.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID1);
                                if (cmbFeesType.Items.Count > 0)
                                {
                                   
                                    cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID;
                                    cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
                                }
                            }
                         }
                    }
                } 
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
        
        
            //DomainContext objContext = new DomainContext(new ManageInstitute());
            //try
            //{
            //    if (txtId.Text == "-1")
            //    {

            //        cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
            //        if (cmbInstitute.Items.Count > 0)
            //        {
            //            cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
            //            cmbInstitute.DisplayMember = EntityMapper.School.NAME;

            //            objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute.SelectedValue);
            //            cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
            //            if (cmbBranch.Items.Count > 0)
            //            {
            //                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
            //                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;

            //                objContext.AddField(EntityMapper.Classes.BRANCHID, cmbBranch.SelectedValue);
            //                cmbClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
            //                if (cmbClass.Items.Count > 0)
            //                {
            //                    cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;
            //                    cmbClass.DisplayMember = EntityMapper.Classes.CLASSNAME;

            //                    objContext.AddField(EntityMapper.FeesType.CLASSId, cmbClass.SelectedValue);
            //                    cmbFeesType.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID);
            //                    if (cmbFeesType.Items.Count > 0)
            //                    {
            //                        cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID;
            //                        cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
            //                    }
            //                }

                           
            //            }

            //        }


            //    }
            //    else
            //    {
            //        //objContext.AddField(EntityMapper.School.SCHOOLID, SchoolId);
            //        cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
            //        cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
            //        cmbInstitute.SelectedValue = SchoolId;
            //        cmbInstitute.DisplayMember = EntityMapper.School.NAME;

            //        objContext.AddField(EntityMapper.Branch.SCHOOLID, SchoolId);
            //        cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
            //        cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
            //        cmbBranch.SelectedValue = BranchId;
            //        cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;

            //        objContext.AddField(EntityMapper.Classes.BRANCHID, BranchId);
            //        cmbClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
            //        cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;
            //        cmbClass.SelectedValue = ClassId;
            //        cmbClass.DisplayMember = EntityMapper.Classes.CLASSNAME;

            //        objContext.AddField(EntityMapper.FeesType.CLASSId, ClassId);
            //        cmbFeesType.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID);
            //        cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID;
            //        cmbFeesType.SelectedValue = FeesTypeId;
            //        cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
            //        if (grdFeesScheduleDetail.RowCount > 0)
            //        {
            //            cmbFeesType.Text = grdFeesScheduleDetail[12, 0].Value.ToString();
            //            cmbMonth.Text = grdFeesScheduleDetail[13, 0].Value.ToString();
            //            dtpkDueDate.Value = grdFeesScheduleDetail[10, 0].Value.ConvertDateTime();
            //        }


            //    }


            //}
         
        private void btnSave_Click_1(object sender, EventArgs e)
         {
            DomainContext objContext = new DomainContext(new ManageFees());

            try
            {
                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)
                {

                    if (cmbFeesType.Items.Count == 0)
                    {
                        MessageBox.Show("Fees Type is required.");
                        cmbFeesType.Focus();

                        return;
                    }

                    objContext.AddField(EntityMapper.FeesSchedule.SCHOOLID, cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.FeesSchedule.BRANCHID, cmbBranch.SelectedValue);
                    objContext.AddField(EntityMapper.FeesSchedule.CLASSID, cmbClass.SelectedValue);
                    objContext.AddField(EntityMapper.FeesSchedule.ACTIVE, true);
                    objContext.AddField(EntityMapper.FeesSchedule.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesSchedule.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesSchedule.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesSchedule.MODIFIEDBY,"Anonymous");
                    objContext.AddField(EntityMapper.FeesSchedule.YEAR, numericUpDownYear.Value);
                    objContext.AddRecord(EntityMapper.Entities.FEESSCHEDULE);

                    for (int count = 0; count < grdFeesScheduleDetail.RowCount; count++)
                    {

                        objContext.AddField(EntityMapper.FeesScheduleDetail.FEESTYPEID, grdFeesScheduleDetail[5, count].Value);
                        objContext.AddField(EntityMapper.FeesScheduleDetail.DUEDATE, grdFeesScheduleDetail[4, count].Value);
                        objContext.AddField(EntityMapper.FeesScheduleDetail.MONTH, grdFeesScheduleDetail[7, count].Value);
                        objContext.AddRecord(EntityMapper.Entities.FEESSCHEDULEDETAIL);
                        objContext.Append();


                    }
                    objContext.Submit();
                    objContext.Insert(UseTransaction.YES);
                    Saved = 1; //To bypass the SaveDialogBox
                    txtId.Text = objContext.BusinessObject.ConvertManageFees().ID.ToString(); //New Id store in txtId 
                    MessageBox.Show("New record has been created successfully....", "Edoft");
                    objContextD.AddField(EntityMapper.FeesSchedule.FEESSCHEDULEID, txtId.Text);
                    objContextD.Load(EntityMapper.Entities.FEESSCHEDULE, DomainMapper.GET_FEESSCHEDULE_BY_ID);
                }
                else //update
                {


                    if (cmbFeesType.Items.Count < 0)
                    {
                        MessageBox.Show("Fees Type is required.");
                        cmbFeesType.Focus();

                        return;
                    }
                    objContext.AddField(EntityMapper.FeesSchedule.FEESSCHEDULEID, txtId.Text.ConvertInteger());
                    objContext.AddField(EntityMapper.FeesSchedule.SCHOOLID, cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.FeesSchedule.BRANCHID, cmbBranch.SelectedValue);
                    objContext.AddField(EntityMapper.FeesSchedule.CLASSID, cmbClass.SelectedValue);
                    objContext.AddField(EntityMapper.FeesSchedule.ACTIVE, true);
                    objContext.AddField(EntityMapper.FeesSchedule.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesSchedule.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesSchedule.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesSchedule.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesSchedule.YEAR, numericUpDownYear.Value);
                    objContext.AddRecord(EntityMapper.Entities.FEESSCHEDULE);
                    objContext.Submit();
                    for (int count = 0; count < grdFeesScheduleDetail.RowCount ; count++)
                    {
                        objContext.AddField(EntityMapper.FeesScheduleDetail.FEESSCHEDULEID, txtId.Text.ConvertInteger());
                        objContext.AddField(EntityMapper.FeesScheduleDetail.FEESSCHEDULEDETAILID, grdFeesScheduleDetail[9, count].Value);
                        objContext.AddField(EntityMapper.FeesScheduleDetail.FEESTYPEID, grdFeesScheduleDetail[11, count].Value);
                        objContext.AddField(EntityMapper.FeesScheduleDetail.DUEDATE, grdFeesScheduleDetail[10, count].Value);
                        objContext.AddField(EntityMapper.FeesScheduleDetail.MONTH, grdFeesScheduleDetail[13, count].Value);
                        objContext.AddRecord(EntityMapper.Entities.FEESSCHEDULEDETAIL);
                        objContext.Submit();


                    }

                    objContext.Update(UseTransaction.YES);
                    Saved = 1; //To bypass the SaveDialogBox
                  //  txtId.Text = objContext.BusinessObject.ConvertManageFees().ID.ToString(); //New Id store in txtId 
                    MessageBox.Show("New record has been updated successfully....", "Edoft");

                }
                SaveCloseFlag = 1;//To bypass the SaveDialogBox
                // EdoftExpress.Utility.GUIUtility.intSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                // EdoftExpress.Utility.GUIUtility.intSelectedValue2 = txtId.Text.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = txtId.Text.ConvertInteger();
                btnDelete.Enabled = true; //Enable the Delete button
                btnSaveNew.Enabled = true; //Enable the Save As New button 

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
        private void cmbInstitute_SelectedValueChanged(object sender, EventArgs e)
        {
            if (AllowLoad)
            {
                if (cmbInstitute.DisplayMember == EntityMapper.School.NAME)
                {
                    DomainContext objContext = new DomainContext(new ManageInstitute());

                    try
                    {

                        objContext.AddField(EntityMapper.Branch.SCHOOLID, cmbInstitute.SelectedValue);
                        cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                        if (cmbBranch.DataSource != null)
                        {
                            cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                            cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                        }
                        else
                        {

                            cmbClass.DataSource = null;
                            cmbFeesType.DataSource = null;
                        }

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
        }


        private void cmbBranch_SelectedValueChanged(object sender, EventArgs e)
        {
            if (AllowLoad)
            {
                if (cmbBranch.DisplayMember == EntityMapper.Branch.BRANCHNAME)
                {
                    DomainContext objContext = new DomainContext(new ManageInstitute());

                    try
                    {

                        objContext.AddField(EntityMapper.Classes.BRANCHID, cmbBranch.SelectedValue);
                        cmbClass.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASSES_BY_BRANCH_ID);
                        cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;
                        cmbClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                        if (cmbClass.Items.Count > 0)
                        {
                            objContext.AddField(EntityMapper.FeesType.CLASSId, cmbClass.SelectedValue);
                            cmbFeesType.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID1);
                            if (cmbFeesType.Items.Count > 0)
                            {
                                cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID;
                                cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
                            }
                        }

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
        }

        private void btnSaveandNew_Click(object sender, EventArgs e)
        {


            btnSave_Click_1(sender, e);

            if (Saved == 1)
            {
                txtId.Text = "-1";
                // BindSchool();
                foreach (Control CtrlMain in Controls)
                {
                    foreach (Control CtrlTab in CtrlMain.Controls)
                    {
                        foreach (Control CtrTextBox in CtrlTab.Controls)
                        {
                            TextBox txtTemp = CtrTextBox as TextBox;
                            if (txtTemp != null)
                            {
                                txtTemp.Text = null;
                            }

                        }


                    }
                }
            }
            else
            {
                Saved = 1;

            }
        }

        private void btnSaveNew_Click(object sender, EventArgs e)
        {
            txtId.Text = "-1";
            Saved = 0;
            btnSave_Click_1(sender, e);
        }

        private void btnSaveClose_Click(object sender, EventArgs e)
        {
            SaveAndClose = 1;
            if (Saved == 0)
            {
                btnSave_Click_1(sender, e);
                if (cmbFeesType.Text != "")
                {
                    this.Close();
                }
            }

            else if (Saved != 0)
            {

                if (MessageBox.Show("Do you want to close?", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {

                    this.Close();
                }

            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {

                try
                {
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertFeesSchedule());
                    objContextD.Submit();
                    objContextD.Delete(UseTransaction.NO);
                    MessageBox.Show("Deleted successfully");
                    SaveAndClose = 1;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmManageFeesScheduleDetail_FormClosing(object sender, FormClosingEventArgs e)
        {

            MainWindow objForm = (MainWindow)Application.OpenForms["MainWindow"];
            if (SaveAndClose == 0)
            {
                DialogResult result = new DialogResult();
                if (Saved == 0) //If changes is occur but not save 
                {
                    result = MessageBox.Show("Do you want to save the changes?", "Edoft", MessageBoxButtons.YesNoCancel);
                    if (result == DialogResult.Cancel)
                    {
                        e.Cancel = true;
                        EdoftExpress.Utility.GUIUtility.result = DialogResult.Cancel;

                    }
                    else if (result == DialogResult.Yes) //Save the changes
                    {
                        btnSave_Click_1(sender, e);
                        if (SaveCloseFlag == 1) //If Insert or update process done successfully
                        {

                            EdoftExpress.Utility.GUIUtility.IsDetailOpen = 0;
                            objForm.spltPanelUpper.Panel1.Enabled = true;
                            EdoftExpress.Utility.GUIUtility.result = DialogResult.Yes;


                        }
                        else
                        {
                            e.Cancel = true;
                        }

                    }
                    else if (result == DialogResult.No)
                    {
                        objForm.Enabled = true;
                        EdoftExpress.Utility.GUIUtility.IsDetailOpen = 0;
                        EdoftExpress.Utility.GUIUtility.result = DialogResult.No;


                    }
                }
                else if (Saved == 1) //If record is allready save then bypass the save dialogbox and show close dialogbox
                {
                    result = MessageBox.Show("Do you want to close?", "Edoft", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        EdoftExpress.Utility.GUIUtility.IsDetailOpen = 0;
                        EdoftExpress.Utility.GUIUtility.result = DialogResult.Yes;
                        Saved = 0;


                    }
                    else
                    {
                        e.Cancel = true;
                        EdoftExpress.Utility.GUIUtility.result = DialogResult.No;

                    }
                }


            }
        }



        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {
           

        }

        private void cmbBranch_SelectionChangeCommitted(object sender, EventArgs e)
        {
            
        }

        private void btnAddFeesSchedule_Click(object sender, EventArgs e)
        {
            int iCol;
            if (EdoftExpress.GlobalVariabel.SelectedRowId == null)
            {
               

                if (cmbFeesType.Items.Count > 0 && btnAddFeesSchedule.Text == "Add")
                {
                    grdFeesScheduleDetail.Rows.Add("Edit", "Delete", "", "", dtpkDueDate.Value.ToShortDateString(), cmbFeesType.SelectedValue.ToString(), cmbFeesType.Text.ToString(), cmbMonth.Text.ToString());

                    btnAddFeesSchedule.Text = "Edit";
                    grdFeesScheduleDetail.Rows[grdFeesScheduleDetail.Rows.Count -1].Selected = true;
                }

                else if (cmbFeesType.Items.Count > 0 && btnAddFeesSchedule.Text == "Edit")
                {
                   
                    grdFeesScheduleDetail.Rows[SelectedRow].SetValues("Edit", "Delete", "", "", dtpkDueDate.Value.ToShortDateString(), cmbFeesType.SelectedValue, cmbFeesType.Text, cmbMonth.Text);

                }


                else
                {
                    MessageBox.Show("Please insert Fees Type.");
                }

            }


            else
            {
              



                if (cmbFeesType.Items.Count > 0 && btnAddFeesSchedule.Text == "Add")
                {
                    try
                    {

                    objContextGrid.AddField(EntityMapper.FeesScheduleDetail.FEESSCHEDULEID,txtId.Text);
                    objContextGrid.AddField(EntityMapper.FeesScheduleDetail.FEESTYPEID,cmbFeesType.SelectedValue);
                    objContextGrid.AddField(EntityMapper.FeesScheduleDetail.DUEDATE,dtpkDueDate.Value);
                    objContextGrid.AddField(EntityMapper.FeesScheduleDetail.MONTH,cmbMonth.Text);
                    objContextGrid.AddRecord(EntityMapper.Entities.FEESSCHEDULEDETAIL);
                    objContextGrid.Submit();
                    objContextGrid.Insert(UseTransaction.NO);

                    objContextGrid.AddField(EntityMapper.FeesScheduleDetail.FEESSCHEDULEID, GlobalVariabel.SelectedRowId);
                    grdFeesScheduleDetail.DataSource = EdoftExpress.Utility.Converter.ConvertIlistToDataTable(objContextGrid.Load(EntityMapper.Entities.FEESSCHEDULEDETAIL, DomainMapper.GET_FEESSCHEDULEDETAIL_BY_FEESSCHEDULE_ID));
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                   

                



                }

                else if (cmbFeesType.Items.Count > 0 && btnAddFeesSchedule.Text == "Edit")
                {
                    //   grdFeesScheduleDetail.Rows[SelectedRow].SetValues("Edit", "Delete", cmbFeesType.Text, cmbMonth.Text, dtpkDueDate.Value, cmbFeesType.SelectedValue);
                    // grdFeesScheduleDetail.Rows[SelectedRow].SetValues("Edit", "Delete", "", "","","","","",txtId.Text,"", dtpkDueDate.Value,cmbFeesType.SelectedValue,cmbFeesType.Text, cmbMonth.Text);
                    grdFeesScheduleDetail[13, SelectedRow].Value = cmbMonth.Text;
                    grdFeesScheduleDetail[12, SelectedRow].Value = cmbFeesType.Text;
                    grdFeesScheduleDetail[10, SelectedRow].Value = dtpkDueDate.Value;

                }


                else
                {
                    MessageBox.Show("Please insert Fees Type.");
                }



            }


        }

        private void btnAddInstitute_Click(object sender, EventArgs e)
        {

           
                EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbInstitute.SelectedValue);
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = Convert.ToInt32(cmbInstitute.SelectedValue);
            
            Form objForm = new frmManageInstituteDetail();
            objForm.ShowDialog();

            if (EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue != 0)
            {
                if (txtId.Text == "-1")
                {
                    cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                    cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                    cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                    SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                }
                else
                {
                    SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;

                }

                BindCombo();


            }
            else
            {
                txtId.Text = "-1";
                cmbBranch.DataSource = null;
                cmbClass.DataSource = null;
                BindCombo();
            }
        }

        private void btnAddBranch_Click(object sender, EventArgs e)
        {
            if (cmbInstitute.SelectedValue != null)
            {
                if (cmbInstitute.ValueMember != null)
                {
                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                    
                        EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbBranch.SelectedValue);
                        EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = Convert.ToInt32(cmbBranch.SelectedValue);
                   
                    frmManageBranchDetail objForm = new frmManageBranchDetail();
                    EdoftExpress.Utility.GUIUtility.cmbEnable = 1;
                    objForm.ShowDialog();
                    EdoftExpress.Utility.GUIUtility.cmbEnable = 0;
                    if (EdoftExpress.Utility.GUIUtility.intBranchSelectedValue != 0)
                    {

                        if (txtId.Text == "-1")
                        {
                            cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                            cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                            cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                            cmbBranch.SelectedValue = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
                            SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                            BranchId = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;

                        }
                        else
                        {
                            SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                            BranchId = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;

                        }
                        BindCombo();
                    }
                    else
                    {
                        txtId.Text = "-1";
                        cmbClass.DataSource = null;
                        BindCombo();
                    }
                }

            }
            else
            {
                MessageBox.Show("Add Institute...");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (cmbBranch.SelectedValue != null)
            {

                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = cmbBranch.SelectedValue.ConvertInteger();
               
                    EdoftExpress.GlobalVariabel.SelectedRowId =Convert.ToInt32(cmbClass.SelectedValue);
               
                frmManageClassDetail objForm = new frmManageClassDetail();
                EdoftExpress.Utility.GUIUtility.cmbEnable = 1;
                objForm.ShowDialog();
                EdoftExpress.Utility.GUIUtility.cmbEnable = 0;
                if (EdoftExpress.Utility.GUIUtility.intClassSelectedValue != 0)
                {
                    if (txtId.Text == "-1")
                    {
                        cmbClass.DisplayMember = EntityMapper.Classes.CLASSNAME;
                        cmbClass.ValueMember = EntityMapper.Classes.CLASSESID;
                        cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                        cmbBranch.SelectedValue = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
                        cmbClass.SelectedValue = EdoftExpress.Utility.GUIUtility.intClassSelectedValue;
                        SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                        BranchId = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
                        ClassId = EdoftExpress.Utility.GUIUtility.intClassSelectedValue;

                    }
                    else
                    {
                        SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                        BranchId = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
                        ClassId = EdoftExpress.Utility.GUIUtility.intClassSelectedValue;
                    }
                    BindCombo();
                }
                else
                {
                    txtId.Text = "-1";
                    cmbFeesType.DataSource = null;
                    BindCombo();
                }
            }
            else
            {
                MessageBox.Show("Add Class..");
            }
        }

        private void btnAddFeesType_Click(object sender, EventArgs e)
        {

            if (cmbClass.SelectedValue != null)
            {

                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = cmbBranch.SelectedValue.ConvertInteger();
                
                    EdoftExpress.GlobalVariabel.SelectedRowId =Convert.ToInt32(cmbFeesType.SelectedValue);
             
                frmManageFeesTypeDetail objForm = new frmManageFeesTypeDetail();
                EdoftExpress.Utility.GUIUtility.cmbEnable = 1;
                objForm.ShowDialog();
                EdoftExpress.Utility.GUIUtility.cmbEnable = 0;
                if (EdoftExpress.Utility.GUIUtility.intFeesTypeSelectedValue != 0)
                {
                    if (txtId.Text == "-1")
                    {
                        cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
                        cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID ;
                        cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                        cmbBranch.SelectedValue = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
                        cmbFeesType.SelectedValue = EdoftExpress.Utility.GUIUtility.intFeesTypeSelectedValue;

                        SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                        BranchId = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
                        ClassId = EdoftExpress.Utility.GUIUtility.intClassSelectedValue;
                        FeesTypeId = EdoftExpress.Utility.GUIUtility.intFeesTypeSelectedValue;

                    }
                    else
                    {
                        SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                        BranchId = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
                        ClassId = EdoftExpress.Utility.GUIUtility.intClassSelectedValue;
                        FeesTypeId = EdoftExpress.Utility.GUIUtility.intFeesTypeSelectedValue;

                    }
                    BindCombo();
                }
                else
                {
                    txtId.Text = "-1";
                    BindCombo();
                }
            }
            else
            {
                MessageBox.Show("Add Class..");
            }
        }

        private void cmbFeesType_SelectedValueChanged(object sender, EventArgs e)
        {
            int iCol;
            int iColDate;
            int iColMonth;
            if (AllowLoad)
            {

                {
                    if (txtId.Text == "-1")
                    {
                        iCol = 6;
                        iColDate = 4;
                        iColMonth = 7;

                    }
                    else
                    {
                        iCol = 12;
                        iColDate = 10;
                        iColMonth = 13;

                    }
                    try
                    {

                        if (grdFeesScheduleDetail.RowCount > 0)
                        {

                            for (int iCount = 0; iCount < grdFeesScheduleDetail.RowCount; iCount++)
                            {

                                if (cmbFeesType.Text == grdFeesScheduleDetail[iCol, iCount].Value.ToString() && cmbMonth.Text == grdFeesScheduleDetail[iColMonth, iCount].Value.ToString())
                                {
                                    grdFeesScheduleDetail.Rows[iCount].Selected = true;
                                    cmbMonth.Text = grdFeesScheduleDetail[iColMonth, iCount].Value.ToString();
                                    dtpkDueDate.Value = grdFeesScheduleDetail[iColDate, iCount].Value.ConvertDateTime();

                                    btnAddFeesSchedule.Text = "Edit";
                                    break;

                                }
                                else
                                {
                                    btnAddFeesSchedule.Text = "Add";

                                }

                            }
                        }
                    }



                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message);
                    }

                }
            }

        }

        private void cmbFeesType_SelectionChangeCommitted(object sender, EventArgs e)
        {
          
        }





        private void grdFeesScheduleDetail_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
           
            if (txtId.Text == "-1")
            {
                if (grdFeesScheduleDetail.RowCount > 0)
                    cmbFeesType.Text = grdFeesScheduleDetail[6, e.RowIndex].Value.ToString();
                cmbMonth.Text = grdFeesScheduleDetail[7, e.RowIndex].Value.ToString();
                dtpkDueDate.Value = grdFeesScheduleDetail[4, e.RowIndex].Value.ConvertDateTime();
                btnAddFeesSchedule.Text = "Edit";

            }
            else
            {
                if (grdFeesScheduleDetail.RowCount > 0)
                    cmbFeesType.Text = grdFeesScheduleDetail[12, e.RowIndex].Value.ToString();
                cmbMonth.Text = grdFeesScheduleDetail[13, e.RowIndex].Value.ToString();
                dtpkDueDate.Value = grdFeesScheduleDetail[10, e.RowIndex].Value.ConvertDateTime();
                btnAddFeesSchedule.Text = "Edit";
            
            }
          
           
            if (e.ColumnIndex == 1)
            {
                if (MessageBox.Show("Do you want to delete record? " , "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {

                    try
                    {
                        objContextGrid.AddDeleteEntity(objContextGrid.BusinessObject.DataList[e.RowIndex].ConvertFeesScheduleDetailExplicit());
                        objContextGrid.Submit();
                        objContextGrid.Delete(UseTransaction.NO);

                      
                       
                        
                        objContextGrid.AddField(EntityMapper.FeesScheduleDetail.FEESSCHEDULEID, GlobalVariabel.SelectedRowId);
                        grdFeesScheduleDetail.DataSource = EdoftExpress.Utility.Converter.ConvertIlistToDataTable(objContextGrid.Load(EntityMapper.Entities.FEESSCHEDULEDETAIL, DomainMapper.GET_FEESSCHEDULEDETAIL_BY_FEESSCHEDULE_ID));
                        if (grdFeesScheduleDetail.Rows.Count > 0)
                        {
                            cmbFeesType.Text = grdFeesScheduleDetail[12, SelectedRow].Value.ToString();
                            dtpkDueDate.Value = grdFeesScheduleDetail[10, SelectedRow].Value.ConvertDateTime();
                            cmbMonth.Text = grdFeesScheduleDetail[13, SelectedRow].Value.ToString();
                            btnAddFeesSchedule.Text = "Edit";

                        }
                        else
                        {
                            btnAddFeesSchedule.Text = "Add";
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }


            }
            else if (e.ColumnIndex == 0)
            {



                if (txtId.Text == "-1")
                {
                    cmbMonth.Text = grdFeesScheduleDetail[7, SelectedRow].Value.ToString();
                    cmbFeesType.Text = grdFeesScheduleDetail[6, SelectedRow].Value.ToString();
                    dtpkDueDate.Value = grdFeesScheduleDetail[4, SelectedRow].Value.ConvertDateTime();
                    btnAddFeesSchedule.Text = "Edit";

                    //objContextGrid.AddField(EntityMapper.FeesScheduleDetail.FEESSCHEDULEDETAILID, grdFeesScheduleDetail[3, e.RowIndex].Value);
                    //objContextGrid.AddField(EntityMapper.FeesScheduleDetail.FEESTYPEID, grdFeesScheduleDetail[5, e.RowIndex].Value);
                    //objContextGrid.AddField(EntityMapper.FeesScheduleDetail.DUEDATE, grdFeesScheduleDetail[4, e.RowIndex].Value);
                    //objContextGrid.AddField(EntityMapper.FeesScheduleDetail.MONTH, grdFeesScheduleDetail[7, e.RowIndex].Value);
                    //objContextGrid.AddField(EntityMapper.FeesScheduleDetail.FEESSCHEDULEID, grdFeesScheduleDetail[2, e.RowIndex].Value);
                    //objContextGrid.AddRecord(EntityMapper.Entities.FEESSCHEDULEDETAIL);
                    //objContextGrid.Submit();

                    //objContextGrid.Update(UseTransaction.NO);
                }
                else
                {
                    cmbMonth.Text=grdFeesScheduleDetail[13, SelectedRow].Value.ToString();
                    cmbFeesType.Text = grdFeesScheduleDetail[12, SelectedRow].Value.ToString();
                    dtpkDueDate.Value = grdFeesScheduleDetail[10, SelectedRow].Value.ConvertDateTime();
                    btnAddFeesSchedule.Text = "Edit";
                
                
                }
            
           
            }


        }

        private void grdFeesScheduleDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SelectedRow = e.RowIndex;
        }

        private void grdFeesScheduleDetail_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            //  SelectedRow = e.RowIndex;
        }

        private void frmManageFeesScheduleDetail_FormClosed(object sender, FormClosedEventArgs e)
        {
            objContextGrid = null;
        }

        private void cmbClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
           
        }

        private void grdFeesScheduleDetail_RowEnter_1(object sender, DataGridViewCellEventArgs e)
        {
            SelectedRow = e.RowIndex;
        }

        private void grdFeesScheduleDetail_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            SelectedRow = e.RowIndex;
        }

        private void cmbClass_SelectedValueChanged(object sender, EventArgs e)
        {
            if (AllowLoad)
            {
                if (cmbClass.DisplayMember == EntityMapper.Classes.CLASSNAME)
                {
                    DomainContext objContext = new DomainContext(new ManageInstitute());

                    try
                    {

                        if (cmbClass.Items.Count > 0)
                        {
                            objContext.AddField(EntityMapper.FeesType.CLASSId, cmbClass.SelectedValue);
                            cmbFeesType.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID1);
                            if (cmbFeesType.Items.Count > 0)
                            {
                                cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID;
                                cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
                            }
                        }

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
        }

        private void cmbMonth_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DateTime month = new DateTime(DateTime.Today.Year,cmbMonth.SelectedIndex+1, DateTime.Today.Day);
                     

           dtpkDueDate.Value= month;
            cmbFeesType_SelectionChangeCommitted(sender, e);

         
            btnAddFeesSchedule.Text = "Add";
          
        }

        private void cmbInstitute_TextChanged(object sender, EventArgs e)
        {
            Saved = 0;
        }

        private void grdFeesScheduleDetail_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex == -1)
            {
                // fill gradient background
                Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                e.CellBounds, Color.FromArgb(220, 235, 254), Color.FromArgb(177, 211, 255),
                System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(gradientBrush, e.CellBounds);
                gradientBrush.Dispose();

                //// paint rest of cell
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border |
                DataGridViewPaintParts.ContentForeground);
                e.Handled = true;

            }
        }

       




    }



}

