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
    public partial class frmManageBuildingDetail : EdoftExpress.frmTemplateDetail
    {
        int SaveAndClose = 0;
        int SaveCloseFlag = 0;
        int Saved;
        int SchoolId =-1;
        int BranchId =-1;
        DomainContext objContextD = new DomainContext(new ManageInstitute());
        public frmManageBuildingDetail()
        {
            InitializeComponent();
        }

        private void frmManageBuildingDetail_Load(object sender, EventArgs e)
        {

            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
                objForm1.spltPanelUpper.Panel1Collapsed = true;
                btnMainBar.Text = "Building";
                if (this.ParentForm != null)
                {
                    this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
                }

                if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
                {
                    txtId.Text = Convert.ToString(GlobalVariabel.SelectedRowId);



                    objContext.AddField(EntityMapper.Building.BUILDINGID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objContext.Load(EntityMapper.Entities.BUILDING, DomainMapper.GET_BUILDING_BY_ID);
                    txtActiveExit.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().TotalNoOfActiveExitPoints.ToString();
                    txtAreaFeet.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().TotalAreaSqFt.ToString();
                    txtAreaYard.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().TotalAreaSqYrd.ToString();
                    txtBuildingName.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().BuildingName;
                    txtClassRoom.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().TotalNoOfClassRooms.ToString();
                    txtDescription.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().Description;
                    txtExitPoint.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().TotalNoofExitPoints.ToString();
                    txtFloors.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().TotalNoOfFloors.ToString();
                    txtLabs.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().TotalNoOfLabs.ToString();
                    txtLibraries.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().TotalNoOfLibrary.ToString();
                    txtServantRoom.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().TotalNoOfServantRooms.ToString();
                    txtStaffRooms.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().TotalNoOfStaffRooms.ToString();
                    txtTotalRooms.Text = objContext.BusinessObject.DataList[0].ConvertBuilding().TotalNoOfRooms.ToString();
                      


                    BranchId = objContext.BusinessObject.DataList[0].ConvertBuilding().BranchId.ConvertInteger();

                    if (cmbBranch.Enabled)
                    {
                        objContext.AddField(EntityMapper.Branch.BRANCHID, Convert.ToInt32(BranchId));
                        objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_ID);
                        SchoolId = objContext.BusinessObject.DataList[0].ConvertBranch().SchoolId.ConvertInteger();
                    }

                }



                else
                {


                    btnSaveNew.Enabled = false;  //In "New" case
                    btnDelete.Enabled = false;   //In New case 
                }
                Saved = 1;

         
                if (!cmbBranch.Enabled)
                {
                    SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                    BranchId = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;

                }

                BindCombo();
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

        public void BindCombo()
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
                cmbInstitute.DisplayMember = EntityMapper.School.NAME;
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
               
                
                if ( !cmbBranch.Enabled || txtId.Text != "-1")
                {
                                   
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    cmbInstitute.SelectedValue = SchoolId;
                    objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                    cmbBranch.SelectedValue = BranchId;
                }
                else
                {
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                    
                   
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
       
      
        private void btnSave_Click_1(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
              
                if (cmbInstitute.SelectedValue == null)
                {
                    MessageBox.Show("Institute name is required.");
                    return;
                }
                if (cmbBranch.SelectedItem == null)
                {
                    MessageBox.Show("Branch name is required.");
                    return;
                }
                   if (txtBuildingName.Text == "" || txtBuildingName.Text.Length <= 0)
                    {
                        MessageBox.Show("Building name is required.");
                        txtBuildingName.Focus();

                        return;
                    }

                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)
                {

                 
                   
                        objContext.AddField(EntityMapper.Building.BUILDINGNAME, txtBuildingName.Text);
                   
                    foreach (Control Ctrl in tbpGeneral.Controls) { TextBox txtCtrl = Ctrl as TextBox; if (txtCtrl != null && txtCtrl.Tag == "Integer" && txtCtrl.Text=="") { txtCtrl.Text = "0"; } else if (txtCtrl != null && txtCtrl.Tag == "Decimal" &&txtCtrl.Text=="") { txtCtrl.Text = "0.00"; } }
                    objContext.AddField(EntityMapper.Building.SCHOOLID, cmbInstitute.SelectedValue);
                    

                    objContext.AddField(EntityMapper.Building.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));

                    objContext.AddField(EntityMapper.Building.DESCRIPTION,txtDescription.Text);
                    objContext.AddField(EntityMapper.Building.TOTALAREASQFT,txtAreaFeet.Text);
                    objContext.AddField(EntityMapper.Building.TOTALAREASQYRD, txtAreaYard.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFACTIVEEXITPOINTS,txtActiveExit.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFCLASSROOMS, txtClassRoom.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFEXITPOINTS, txtExitPoint.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFFLOORS, txtFloors.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFLABS, txtLabs.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFLIBRARY, txtLibraries.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFROOMS, txtTotalRooms.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFSERVANTROOMS, txtServantRoom.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFSTAFFROOMS, txtStaffRooms.Text);
                    objContext.AddField(EntityMapper.Building.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Building.CREATEDBY,"Anonymous");
                    objContext.AddField(EntityMapper.Building.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Building.MODIFIEDBY,"Anonymous");
                    objContext.AddField(EntityMapper.Building.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.BUILDING);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    Saved = 1; //To bypass the SaveDialogBox
                    txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString(); //New Id store in txtId 
                    MessageBox.Show("New record  created successfully....", "Edoft");
                    btnDelete.Enabled = true;
                }
                else //update
                {
                    
                        objContext.AddField(EntityMapper.Building.BUILDINGNAME, txtBuildingName.Text);
                   
                    foreach (Control Ctrl in tbpGeneral.Controls) { TextBox txtCtrl = Ctrl as TextBox; if (txtCtrl != null && txtCtrl.Tag == "Integer" && txtCtrl.Text == "") { txtCtrl.Text = "0"; } else if (txtCtrl != null && txtCtrl.Tag == "Decimal" && txtCtrl.Text == "") { txtCtrl.Text = "0.00"; } }
                    objContext.AddField(EntityMapper.Building.BUILDINGID, txtId.Text);
                    objContext.AddField(EntityMapper.Building.SCHOOLID,cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.Building.BRANCHID,cmbBranch.SelectedValue);
                    
                    objContext.AddField(EntityMapper.Building.DESCRIPTION, txtDescription.Text);
                    objContext.AddField(EntityMapper.Building.TOTALAREASQFT, txtAreaFeet.Text);
                    objContext.AddField(EntityMapper.Building.TOTALAREASQYRD, txtAreaYard.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFACTIVEEXITPOINTS, txtActiveExit.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFCLASSROOMS, txtClassRoom.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFEXITPOINTS, txtExitPoint.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFFLOORS, txtFloors.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFLABS, txtLabs.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFLIBRARY, txtLibraries.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFROOMS, txtTotalRooms.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFSERVANTROOMS, txtServantRoom.Text);
                    objContext.AddField(EntityMapper.Building.TOTALNOOFSTAFFROOMS, txtStaffRooms.Text);
                    objContext.AddField(EntityMapper.Building.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Building.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Building.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Building.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Building.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.BUILDING);
                    objContext.Submit();
                    objContext.Update(UseTransaction.NO);
                    Saved = 1;
                    txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString();
                    MessageBox.Show("Record updated successfully....", "Edoft");
                }
                SaveCloseFlag = 1;//To bypass the SaveDialogBox
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = cmbBranch.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intBuildingSelectedValue = txtId.Text.ConvertInteger();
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

        private void btnSaveandNew_Click(object sender, EventArgs e)
        {


            btnSave_Click_1(sender, e);

            if (Saved == 1)
            {
                txtId.Text = "-1";
                btnDelete.Enabled = false;
                BindCombo();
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
                if (txtBuildingName.Text != "")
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
                    objContextD.AddField(EntityMapper.Building.BUILDINGID,Convert.ToInt32(txtId.Text));
                    objContextD.Load(EntityMapper.Entities.BUILDING,DomainMapper.GET_BUILDING_BY_ID);
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertBuilding());
                    objContextD.Submit();
                    objContextD.Delete(UseTransaction.NO);
                    MessageBox.Show("Deleted successfully");
                    EdoftExpress.Utility.GUIUtility.intBuildingSelectedValue = 0;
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

        private void txtChanged_TextChanged(object sender, EventArgs e)
        {
            Saved = 0;
        }

        private void textString_Validating(object sender, CancelEventArgs e)
        {
            if (txtBuildingName.Text == "")
            {
                errProvider.SetError(txtBuildingName, "Building name is requried. ");
               // txtBuildingName.Focus();
                txtBuildingName.BackColor = System.Drawing.Color.AliceBlue;
            }
            else
            {
                errProvider.SetError(txtBuildingName, "");
                txtBuildingName.BackColor = System.Drawing.Color.White;

            }
        }

        private void textInteger_Validating(object sender, CancelEventArgs e)
        {
            TextBox currentTextBox = (TextBox)sender;

            Regex regex = new Regex("^[0-9]*$");
            if (regex.IsMatch(currentTextBox.Text))
            {
                errProvider.SetError(currentTextBox, String.Empty);
                currentTextBox.BackColor = System.Drawing.Color.White;
            }
            else
            {
             
                errProvider.SetError(currentTextBox,
                      "Only numbers may be entered here ");
                currentTextBox.BackColor = System.Drawing.Color.AliceBlue;

            }
            if (currentTextBox.Text == "")
            {
                currentTextBox.Text = "0";
            }


        }

        private void txtDecimal_Validating(object sender, CancelEventArgs e)
        {
            TextBox currentTextBox = (TextBox)sender;

            Regex regex = new Regex("^[0-9]*.[0-9]*$");
            if (regex.IsMatch(currentTextBox.Text))
            {
                errProvider.SetError(currentTextBox, String.Empty);
                currentTextBox.BackColor = System.Drawing.Color.White;
            }
            else
            {
               
                errProvider.SetError(currentTextBox,
                      "Only Decimal numbers may be entered here ");
                currentTextBox.BackColor = System.Drawing.Color.AliceBlue;

            }
            if (currentTextBox.Text == "")
            {
                currentTextBox.Text = "0.000";
            }

        }

        private void frmManageBuildingDetail_FormClosing(object sender, FormClosingEventArgs e)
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

      
       

        private void btnAddInstitute_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {


                EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbInstitute.SelectedValue);
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = Convert.ToInt32(cmbInstitute.SelectedValue);
                SchoolId = Convert.ToInt32(cmbInstitute.SelectedValue);
                frmManageInstituteDetail objForm = new frmManageInstituteDetail();
                objForm.btnSaveandNew.Visible = false;
                objForm.btnDelete.Visible = false;
                objForm.ShowDialog();
                cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;

                if (SchoolId != EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue)
                {
                    cmbBranch.DataSource = null;
                    cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                    cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                }
              
                Saved = 0;



            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddBranch_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbInstitute.SelectedValue != null)
                {
                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = Convert.ToInt32(cmbInstitute.SelectedValue);
                    EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbBranch.SelectedValue);
                    EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = Convert.ToInt32(cmbBranch.SelectedValue);
                    frmManageBranchDetail objForm = new frmManageBranchDetail();
                    objForm.cmbInstitute.Enabled = false;
                    objForm.btnAddInstitute.Enabled = false;
                    objForm.btnDelete.Visible = false;
                    objForm.btnSaveandNew.Visible = false;
                    objForm.ShowDialog();

                    cmbInstitute_SelectionChangeCommitted(sender, e);
                    cmbBranch.SelectedValue = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;

                    Saved = 0;
                }

                else
                {
                    MessageBox.Show("Add Institute first.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
    }


        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {

                objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                Saved = 0;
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

        private void cmbBranch_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                Saved = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void frmManageBuildingDetail_FormClosed(object sender, FormClosedEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
        }

        
    }
}
