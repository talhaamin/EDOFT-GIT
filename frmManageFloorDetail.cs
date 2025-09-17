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
    public partial class frmManageFloorDetail : EdoftExpress.frmTemplateDetail
    {
        int SaveAndClose = 0;
        int SaveCloseFlag = 0;
        int Saved;
        int SchoolId = -1;
        int BranchId = -1;
        int BuildingId = -1;

        DomainContext objContextD = new DomainContext(new ManageInstitute());
        public frmManageFloorDetail()
        {
            InitializeComponent();
        }

        private void frmManageFloorDetail_Load(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
                {
            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
            objForm1.spltPanelUpper.Panel1Collapsed = true;
            
            btnMainBar.Text = "Floor";
            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }
            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {
                txtId.Text =Convert.ToString(GlobalVariabel.SelectedRowId);
             

                

                    objContext.AddField(EntityMapper.Floor.FLOORID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objContext.Load(EntityMapper.Entities.FLOOR, DomainMapper.GET_FLOOR_BY_ID);
                   
                   txtDescription.Text = objContext.BusinessObject.DataList[0].ConvertFloor().Description;
                   txtClassRoom.Text = objContext.BusinessObject.DataList[0].ConvertFloor().TotalNoOfClassRooms.ToString();
                   txtFloor.Text = objContext.BusinessObject.DataList[0].ConvertFloor().FloorName;
                   txtLabs.Text = objContext.BusinessObject.DataList[0].ConvertFloor().TotalNoOfLabs.ToString();
                   txtLibraries.Text = objContext.BusinessObject.DataList[0].ConvertFloor().TotalNumberOfLibraries.ToString();
                   txtServantRoom.Text = objContext.BusinessObject.DataList[0].ConvertFloor().TotalNoOfStaffRooms.ToString();
                   txtStaffRooms.Text = objContext.BusinessObject.DataList[0].ConvertFloor().TotalNoOfStaffRooms.ToString();
                   txtTotalRooms.Text = objContext.BusinessObject.DataList[0].ConvertFloor().TotalNoOfRooms.ToString();




                   if (cmbBuilding.Enabled)
                   {
                       BuildingId = objContext.BusinessObject.DataList[0].ConvertFloor().BuildingId.ConvertInteger();

                       objContext.AddField(EntityMapper.Building.BUILDINGID, Convert.ToInt32(BuildingId));
                       objContext.Load(EntityMapper.Entities.BUILDING, DomainMapper.GET_BUILDING_BY_ID);
                       BranchId = objContext.BusinessObject.DataList[0].ConvertBuilding().BranchId.ConvertInteger();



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

         
        
      

         if (!cmbBuilding.Enabled)
         {

            
             SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
             BranchId = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
             BuildingId = EdoftExpress.Utility.GUIUtility.intBuildingSelectedValue;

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
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBuilding.ValueMember = EntityMapper.Building.BUILDINGID;
                cmbBuilding.DisplayMember = EntityMapper.Building.BUILDINGNAME;
                if (!cmbBuilding.Enabled || txtId.Text != "-1")
                {
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    cmbInstitute.SelectedValue = SchoolId;
                    objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                    cmbBranch.SelectedValue = BranchId;
                    objContext.AddField(EntityMapper.Building.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                    cmbBuilding.DataSource = objContext.Load(EntityMapper.Entities.BUILDING, DomainMapper.GET_BUILDING_BY_BRANCH_ID);
                    cmbBuilding.SelectedValue = Convert.ToInt32(BuildingId);                      
                          
                    
                
                }
         

                else if (txtId.Text == "-1")
                {
                    cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOLS_SORT);
                    objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                    objContext.AddField(EntityMapper.Building.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                    cmbBuilding.DataSource = objContext.Load(EntityMapper.Entities.BUILDING, DomainMapper.GET_BUILDING_BY_BRANCH_ID);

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


       

       
        private void frmManageFloorDetail_FormClosing(object sender, FormClosingEventArgs e)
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


        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (cmbInstitute.SelectedItem == null)
            {
                MessageBox.Show("Institute name is required.");
                cmbInstitute.Focus(); return;
            }

            if (cmbBranch.SelectedItem == null)
            {
                MessageBox.Show("Branch name is required.");
                cmbBranch.Focus(); return;
            }

            if (cmbBuilding.SelectedItem == null)
            {
                MessageBox.Show("Building name is required.");
                cmbBuilding.Focus(); return;
            }
            if (txtFloor.Text == "" || txtFloor.Text.Length <= 0)
            {
                MessageBox.Show("Floor is required.");
                txtFloor.Focus();

                return;
            }
           
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0)
                {

                   
                   
                        objContext.AddField(EntityMapper.Floor.FLOORNAME, txtFloor.Text);
                   

              
                    foreach (Control Ctrl in tbpGeneral.Controls) { TextBox txtCtrl = Ctrl as TextBox; if (txtCtrl != null && txtCtrl.Tag == "Integer" && txtCtrl.Text == "") { txtCtrl.Text = "0"; } }
                    objContext.AddField(EntityMapper.Floor.BRANCHID, cmbBranch.SelectedValue);
                    objContext.AddField(EntityMapper.Floor.SCHOOOLID, cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.Floor.BUILDINGID, cmbBuilding.SelectedValue);
                    objContext.AddField(EntityMapper.Floor.DESCRIPTION, txtDescription.Text);
                    objContext.AddField(EntityMapper.Floor.TOTALNOOFCLASSROOMS, txtClassRoom.Text);
                    objContext.AddField(EntityMapper.Floor.TOTALNOOFLABS, txtLabs.Text);
                    objContext.AddField(EntityMapper.Floor.TOTALNOOFROOMS, txtTotalRooms.Text);
                    objContext.AddField(EntityMapper.Floor.TOTALNOOFSERVANTROOMS, txtServantRoom.Text);
                    objContext.AddField(EntityMapper.Floor.TOTALNOOFSTAFFROOMS, txtStaffRooms.Text);
                    objContext.AddField(EntityMapper.Floor.TOTALNUMBEROFLIBRARIES, txtLibraries.Text);
                    objContext.AddField(EntityMapper.Floor.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Floor.CREATEDBY,"Anonymous");
                    objContext.AddField(EntityMapper.Floor.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Floor.MODIFIEDBY,"Anonymous");
                    objContext.AddField(EntityMapper.Floor.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.FLOOR);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.NO);
                    Saved = 1; //To bypass the SaveDialogBox
                    txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString(); //New Id store in txtId 
                    MessageBox.Show("New record  created successfully....", "Edoft");
                    btnDelete.Enabled = true;
                }
                else //update
                {
                   
                        objContext.AddField(EntityMapper.Floor.FLOORNAME, txtFloor.Text);
                  

                    foreach (Control Ctrl in tbpGeneral.Controls) { TextBox txtCtrl = Ctrl as TextBox; if (txtCtrl != null && txtCtrl.Tag == "Integer" && txtCtrl.Text == "") { txtCtrl.Text = "0"; } }
                    objContext.AddField(EntityMapper.Floor.FLOORID, txtId.Text);
                    objContext.AddField(EntityMapper.Floor.SCHOOOLID,cmbInstitute.SelectedValue);
                    objContext.AddField(EntityMapper.Floor.BRANCHID,cmbBranch.SelectedValue);
                    objContext.AddField(EntityMapper.Floor.BUILDINGID,cmbBuilding.SelectedValue);
                    objContext.AddField(EntityMapper.Floor.DESCRIPTION, txtDescription.Text);
                    objContext.AddField(EntityMapper.Floor.TOTALNOOFCLASSROOMS, txtClassRoom.Text);
                    objContext.AddField(EntityMapper.Floor.TOTALNOOFLABS,txtLabs.Text);
                    objContext.AddField(EntityMapper.Floor.TOTALNOOFROOMS, txtTotalRooms.Text);
                    objContext.AddField(EntityMapper.Floor.TOTALNOOFSERVANTROOMS,txtServantRoom.Text);
                    objContext.AddField(EntityMapper.Floor.TOTALNOOFSTAFFROOMS,txtStaffRooms.Text);
                    objContext.AddField(EntityMapper.Floor.TOTALNUMBEROFLIBRARIES,txtLibraries.Text);

                    objContext.AddField(EntityMapper.Floor.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Floor.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Floor.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.Floor.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.Floor.ACTIVE, true);
                    objContext.AddRecord(EntityMapper.Entities.FLOOR);
                    objContext.Submit();
                    objContext.Update(UseTransaction.NO);
                    Saved = 1;
                    txtId.Text = objContext.BusinessObject.ConvertManageInstitute().ID.ToString();
                    MessageBox.Show("Record has been updated successfully....", "Edoft");
                }
                SaveCloseFlag = 1;//To bypass the SaveDialogBox
                EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = cmbInstitute.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = cmbBranch.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intBuildingSelectedValue = cmbBuilding.SelectedValue.ConvertInteger();
                EdoftExpress.Utility.GUIUtility.intFloorSelectedValue= txtId.Text.ConvertInteger();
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
            //    BindCombo();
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
                if (txtFloor.Text != "")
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
                    objContextD.AddField(EntityMapper.Floor.FLOORID,Convert.ToInt32(txtId.Text));
                    objContextD.Load(EntityMapper.Entities.FLOOR,DomainMapper.GET_FLOOR_BY_ID);
                    objContextD.AddDeleteEntity(objContextD.BusinessObject.DataList[0].ConvertFloor());
                    objContextD.Submit();
                    objContextD.Delete(UseTransaction.NO);
                    MessageBox.Show("Deleted successfully");
                    SaveAndClose = 1;
                    EdoftExpress.Utility.GUIUtility.intFloorSelectedValue = 0;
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

        private void txtFloor_Validating(object sender, CancelEventArgs e)
        {
            if (txtFloor.Text == "")
            {
                errProvider.SetError(txtFloor, "Floor is requried. ");
               // txtFloor.Focus();
                txtFloor.BackColor = System.Drawing.Color.AliceBlue;
            }
            else
            {
                errProvider.SetError(txtFloor, "");
                txtFloor.BackColor = System.Drawing.Color.White;

            }
        }

        private void txtInteger_Validating(object sender, CancelEventArgs e)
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
                e.Cancel = true;
                errProvider.SetError(currentTextBox,
                      "Only numbers may be entered here ");
                currentTextBox.BackColor = System.Drawing.Color.AliceBlue;

            }
            if (currentTextBox.Text == "")
            {
                currentTextBox.Text = "0";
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
                objForm.btnDelete.Visible = false;
                objForm.btnSaveandNew.Visible = false;
                objForm.ShowDialog();
               
                cmbInstitute.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL,DomainMapper.GET_SCHOOLS_SORT);
                cmbInstitute.SelectedValue = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                if (SchoolId != EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue)
                {
                    cmbBranch.DataSource = null;
                    cmbBuilding.DataSource = null;
                    SetCombo();
               
                }

              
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

        private void btnBranch_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                if (cmbInstitute.SelectedValue != null)
                {
                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue = Convert.ToInt32(cmbInstitute.SelectedValue);
                    EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbBranch.SelectedValue);
                    EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = Convert.ToInt32(cmbBranch.SelectedValue);
                    BranchId = Convert.ToInt32(cmbBranch.SelectedValue);
                    frmManageBranchDetail objForm = new frmManageBranchDetail();
                    objForm.btnDelete.Visible = false;
                    objForm.cmbInstitute.Enabled = false;
                    objForm.btnAddInstitute.Enabled = false;
                    objForm.ShowDialog();

                    objContext.AddField(EntityMapper.Branch.SCHOOLID, Convert.ToInt32(cmbInstitute.SelectedValue));
                    cmbBranch.DataSource=objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                    cmbBranch.SelectedValue = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;

                    if (BranchId != EdoftExpress.Utility.GUIUtility.intBranchSelectedValue)
                    {
                        cmbBuilding.DataSource = null;
                        SetCombo();
                     
                    }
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
            finally
            {
                objContext = null;

            }
        }

        private void btnBuilding_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbBranch.SelectedValue != null)
                {

                    EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue =Convert.ToInt32(cmbInstitute.SelectedValue);
                    EdoftExpress.Utility.GUIUtility.intBranchSelectedValue = Convert.ToInt32(cmbBranch.SelectedValue);
                    EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(cmbBuilding.SelectedValue);
                    EdoftExpress.Utility.GUIUtility.intBuildingSelectedValue = Convert.ToInt32(cmbBuilding.SelectedValue);

                    frmManageBuildingDetail objForm = new frmManageBuildingDetail();
                    objForm.btnDelete.Visible = false;
                    objForm.btnSaveandNew.Visible = false;
                    objForm.cmbInstitute.Enabled = false;
                    objForm.cmbBranch.Enabled = false;
                    objForm.btnAddBranch.Enabled = false;
                    objForm.btnAddInstitute.Enabled = false;
                    objForm.ShowDialog();
                    cmbBranch_SelectionChangeCommitted(sender, e);
                    cmbBuilding.SelectedValue = EdoftExpress.Utility.GUIUtility.intBuildingSelectedValue;
                    Saved = 0;




                }

                else
                {
                    MessageBox.Show("Add Branch first.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            { 
            
            }
        }

        private void txtChange_TextChanged(object sender, EventArgs e)
        {
            Saved = 0;
        }

        private void cmbInstitute_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
         
              
                objContext.AddField(EntityMapper.Branch.SCHOOLID,Convert.ToInt32(cmbInstitute.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                cmbBranch_SelectionChangeCommitted(sender,e);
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

            DomainContext objContext = new DomainContext(new ManageInstitute());

            try
            {
             
                
                objContext.AddField(EntityMapper.Building.BRANCHID, Convert.ToInt32(cmbBranch.SelectedValue));
                cmbBuilding.DataSource = objContext.Load(EntityMapper.Entities.BUILDING, DomainMapper.GET_BUILDING_BY_BRANCH_ID);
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

        private void cmbBuilding_SelectionChangeCommitted(object sender, EventArgs e)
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

        void SetCombo()
        {
            cmbInstitute.ValueMember = EntityMapper.School.SCHOOLID;
            cmbInstitute.DisplayMember = EntityMapper.School.NAME;
            cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;
            cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
            cmbBuilding.ValueMember = EntityMapper.Building.BUILDINGID;
            cmbBuilding.DisplayMember = EntityMapper.Building.BUILDINGNAME;
         

        }

        private void frmManageFloorDetail_FormClosed(object sender, FormClosedEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
        }
    }
}
