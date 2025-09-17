using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using DataLayer;
using Utility;


namespace EdoftExpress
{
    public partial class MainWindow : Form
    {
        Form objForm, DashBoard;
        int w;
        private int childFormNumber = 0;
        private string strName = String.Empty;
        public MainWindow()
        {
            InitializeComponent();
        }

        #region File Menu
        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }


        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }
        #region View Menu
        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tlbMain.Visible = toolBarToolStripMenuItem.Checked;
        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            staStrip.Visible = statusBarToolStripMenuItem.Checked;
        }
        #endregion

        #region Window Menu
        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }
        #endregion

        private void MainWindow_Load(object sender, EventArgs e)
        {
            //DashBoard = new frmDashBoard();
            //DashBoard.MdiParent = this;
            //DashBoard.Text = "Dash Board - Shinersoft";
            //DashBoard.Show();
            //  objForm = new MainWindow();
            penSubtaskUser.Dock = DockStyle.Fill;
            penSubtaskStudent.Dock = DockStyle.Fill;
            penSubtaskInstitute.Dock = DockStyle.Fill;
            spltPanelMiddle.Panel2Collapsed = true;
            penSubtaskInstitute.BringToFront();

             EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmDashBoard), this, ref objForm);

            //EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmInstituteDashBoard), this, ref objForm);
            btnDashInstitute.Tag = "1";
            btnDashInstitute.BackgroundImage = global::EdoftExpress.Properties.Resources.btn1;
        }



        public void AddItem()
        {
            try
            {
                cmbFind.Items.Clear();
                string strGrid = string.Empty;
                strGrid = Tag.ToString();
                char delim = ',';
                string[] Values = null;
                Values = strGrid.Split(delim);
                cmbFind.Items.Clear();
                foreach (string item in Values)
                    cmbFind.Items.Add(item.ToString());
                if (cmbFind.Items.Count > 0)
                {
                    cmbFind.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void picMiddleHeading_Click(object sender, EventArgs e)
        {
            if (penSide.Size.Width == 200 && penSide.Size.Width >= 30)
            { this.penSide.Size = new System.Drawing.Size(30, 618); w = 1; }
            else
            {
                this.penSide.Size = new System.Drawing.Size(200, 618); w = 0;
            }
        }











        private void btnFind_MouseEnter(object sender, EventArgs e)
        {

        }

        private void btnBranchTask_Click(object sender, EventArgs e) //this is classtask button
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageClassGrid), this, ref objForm);
            AddItem();
        }

        private void btnInstituteTask_Click(object sender, EventArgs e) //this is section task button
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSectionGrid), this, ref objForm);
            AddItem();


        }

        private void btnUsertask_Click(object sender, EventArgs e) //this is User Rights Button
        {
        }

        private void btnStudentTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentGrid), this, ref objForm);
            AddItem();
        }

        private void btnEmployeeTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeGrid), this, ref objForm);
            AddItem();
        }

        private void btnFeesTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesGrid), this, ref objForm);
            AddItem();

        }

        private void btnClassTask_Click(object sender, EventArgs e) //this is BranchTask Button
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBranchGrid), this, ref objForm);
            AddItem();
        }

        private void btnSectionTask_Click(object sender, EventArgs e) //this isInstiyuteTaskButton
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageInstituteGrid), this, ref objForm);
            AddItem();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cmbFind.Items.Add("item1");
        }

        private void btnUserGroupTask_Click(object sender, EventArgs e) //This is UserTask Button
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageUserGrid), this, ref objForm);
            AddItem();
        }



        private void btnStudentTask2_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAdmissionTypeGrid), this, ref objForm);
            AddItem();
        }

        private void btnDepartmentTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageDepartmentGrid), this, ref objForm);
            AddItem();
        }

        private void btnJobTypeTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageJobTypeGrid), this, ref objForm);
        }

        private void btnJobtitleTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageJobTitleGrid), this, ref objForm);
            AddItem();
        }

        private void btnLeavetypeTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageLeaveTypeGrid), this, ref objForm);
            AddItem();
        }

        private void btnBonustypeTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBonusTypeGrid), this, ref objForm);
            AddItem();
        }

        private void btnTaxtypeTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageTaxTypeGrid), this, ref objForm);
            AddItem();
        }

        private void btnAllowancetypeTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAllowanceTypeGrid), this, ref objForm);
            AddItem();
        }

        private void btnDeductiontypeTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageDeductionTypeGrid), this, ref objForm);
            AddItem();
        }

        private void btnAppraisalType_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAppraisalTypeGrid), this, ref objForm);
            AddItem();
        }

        private void btnShift_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageShiftTypeGrid), this, ref objForm);
        }

        private void btnFeesTypeTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesTypeGrid), this, ref objForm);
            AddItem();

        }

        private void btnPaymentTypeTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManagePaymentTypeGrid), this, ref objForm);
            AddItem();

        }

        private void mnuInstitute1_Click(object sender, EventArgs e)
        {
            DashBoard.Close();
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageInstituteGrid), this, ref objForm);
            penSubtask.Visible = true;
            penSubtaskInstitute.BringToFront();
            AddItem();
        }

        private void mnuBranch_Click(object sender, EventArgs e)
        {
            DashBoard.Close();

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBranchGrid), this, ref objForm);
            penSubtask.Visible = true;
            penSubtaskInstitute.BringToFront();
            AddItem();
        }

        private void mnuDepartment_Click(object sender, EventArgs e)
        {
            DashBoard.Close();
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBuildingsGrid), this, ref objForm);
            penSubtask.Visible = true;
            penSubtaskInstitute.BringToFront();
            AddItem();
        }

        private void mnuSection_Click(object sender, EventArgs e)
        {
            DashBoard.Close();
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSectionGrid), this, ref objForm);
            penSubtask.Visible = true;
            penSubtaskInstitute.BringToFront();
            AddItem();

        }

        private void mnuClass_Click(object sender, EventArgs e)
        {
            DashBoard.Close();

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageClassGrid), this, ref objForm);
            penSubtask.Visible = true;
            penSubtaskInstitute.BringToFront();
            AddItem();
        }

        private void mnuUser1_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageUserGrid), this, ref objForm);

        }

        private void mnuUserGroup_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageUserGroupGrid), this, ref objForm);

        }

        private void mnuStudent1_Click(object sender, EventArgs e)
        {


        }

        private void mnuAdmissionType_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAdmissionTypeGrid), this, ref objForm);

        }

        private void mnuEmployee1_Click(object sender, EventArgs e)
        {

        }

        private void mnuJobType_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageJobTypeGrid), this, ref objForm);

        }

        private void mnuLeaveType_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageLeaveTypeGrid), this, ref objForm);

        }

        private void mnuBonusType_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBonusTypeGrid), this, ref objForm);

        }

        private void mnuTaxType_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageTaxTypeGrid), this, ref objForm);

        }

        private void mnuAllowanceType_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAllowanceTypeGrid), this, ref objForm);

        }

        private void mnuDeductionType_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageDeductionTypeGrid), this, ref objForm);


        }

        private void mnuAppraisalType_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAppraisalTypeGrid), this, ref objForm);

        }

        private void mnuShift_Click(object sender, EventArgs e)
        {

        }

        private void mnuFees1_Click(object sender, EventArgs e)
        {

        }

        private void mnuPaymentType_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManagePaymentTypeGrid), this, ref objForm);

        }

        private void mnuFeesType_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesTypeGrid), this, ref objForm);

        }

        private void tmnuStdGeneral_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.tab = 0;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), this, ref objForm);



        }

        private void tmnuStdMedical_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.tab = 1;

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), this, ref objForm);

        }

        private void tmnuStdEducationHistory_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 2;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), this, ref objForm);


        }

        private void tmnuStdExtracurricular_Click(object sender, EventArgs e)
        {


            {
                EdoftExpress.Utility.GUIUtility.tab = 3;
                EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), this, ref objForm);
            }

        }
        private void tmnuStdAchievements_Click(object sender, EventArgs e)
        {


            EdoftExpress.Utility.GUIUtility.tab = 4;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), this, ref objForm);

        }





        private void tmnuStdRelativesInformation_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 5;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), this, ref objForm);

        }

        private void tmnuFeesManagement_Click(object sender, EventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
            frmPopUpSearch objfrmPopUpSearch = new frmPopUpSearch();
            objfrmPopUpSearch.ShowDialog();
        }

        private void tmnuPayOrderPayment_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.tab = 1;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesDetail), this, ref objForm);


        }

        private void tmnuEmpGeneral_Click(object sender, EventArgs e)
        {


            EdoftExpress.Utility.GUIUtility.tab = 0;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), this, ref objForm);

        }

        private void tmnuEmpEducation_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.tab = 1;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), this, ref objForm);

        }

        private void tmnuInterviewEvaluation_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.tab = 2;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), this, ref objForm);

        }

        private void tmnuEmploymentHistory_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.tab = 3;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), this, ref objForm);

        }

        private void tmnuMedicalInformation_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.tab = 4;

        }

        private void tmnuLeaveAccount_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.tab = 5;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), this, ref objForm);

        }

        private void tmnuEmployeePerformance_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.tab = 6;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), this, ref objForm);

        }

        private void tmnuAttendance_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.tab = 7;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), this, ref objForm);

        }

        private void tmnuPayRoll_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.tab = 8;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), this, ref objForm);

        }

        private void mnuInstituteDashBoard_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmInstituteDashBoard), this, ref objForm);

        }

        private void mnuUserDashBoard_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmUserDashBoard), this, ref objForm);



        }

        private void mnuStudentDashBoard_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmStudentDashBoard), this, ref objForm);

        }

        private void mnuEmployeeDashBoard_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmEmployeeDashBoard), this, ref objForm);


        }

        private void mnuFeesDashBoard_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmFeesDashBoard), this, ref objForm);

        }





        private void picActions_Click(object sender, EventArgs e)
        {

        }

        private void picFind_Click(object sender, EventArgs e)
        {

        }

        private void mnuTimetableDashBoard_Click_1(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmTimetableDashBoard), this, ref objForm);

        }

        private void tmnuStdGridView_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentGrid), this, ref objForm);
            AddItem();

        }

        private void tmnuEmpGridView_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeGrid), this, ref objForm);
            AddItem();

        }

        private void tmnuFeesGridView_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesGrid), this, ref objForm);
            AddItem();

        }

        private void lblUpHeading_Click(object sender, EventArgs e)
        {

        }

        private void cmbFind_SelectedIndexChanged(object sender, EventArgs e)
        {

            switch (cmbFind.SelectedItem.ToString())
            {
                case "Payment Date":
                    { penDateFind.BringToFront(); penDateFind.Visible = true; break; }
                case "Admission Date":
                    { penDateFind.BringToFront(); penDateFind.Visible = true; break; }
                case "Hire Date":
                    { penDateFind.BringToFront(); penDateFind.Visible = true; break; }
                case "Registration Date":
                    { penDateFind.BringToFront(); penDateFind.Visible = true; break; }
                case "No of Student/Class":
                    {


                        panInteger.Visible = true;
                        panInteger.BringToFront();
                        break;
                    }
                case "Seating Capacity":
                    {
                        numUpDownMax.Maximum = EdoftExpress.GlobalVariabel.MaxCapacity;
                        numUpDownMax.Value = EdoftExpress.GlobalVariabel.MaxCapacity;
                        numUpDownMin.Maximum = numUpDownMax.Value - 1;
                        panInteger.Visible = true;
                        panInteger.BringToFront();
                        break;
                    }
                case "Toatal No. of Seats":
                    {
                        numUpDownMax.Maximum = EdoftExpress.GlobalVariabel.MaxSeats;
                        numUpDownMax.Value = EdoftExpress.GlobalVariabel.MaxSeats;
                        numUpDownMin.Maximum = numUpDownMax.Value - 1;
                        panInteger.Visible = true;
                        panInteger.BringToFront();
                        break;
                    }
                case "Roll No":
                    {
                        numUpDownMax.Maximum = EdoftExpress.GlobalVariabel.MaxRollNo;
                        numUpDownMax.Value = EdoftExpress.GlobalVariabel.MaxRollNo;
                        numUpDownMin.Maximum = numUpDownMax.Value - 1;
                        panInteger.Visible = true;
                        panInteger.BringToFront();
                        break;
                    }
                case "G.R No":
                    {
                        numUpDownMax.Maximum = EdoftExpress.GlobalVariabel.MaxGRNO;
                        numUpDownMax.Value = EdoftExpress.GlobalVariabel.MaxGRNO;
                        numUpDownMin.Maximum = numUpDownMax.Value - 1;
                        panInteger.Visible = true;
                        panInteger.BringToFront();
                        break;
                    }
                //case "Reciept No":
                //    {
                //        numUpDownMax.Maximum = EdoftExpress.GlobalVariabel.MaxRecieptNo;
                //        numUpDownMax.Value = EdoftExpress.GlobalVariabel.MaxRecieptNo;
                //        numUpDownMin.Maximum = numUpDownMax.Value - 1;
                //        panInteger.Visible = true;
                //        panInteger.BringToFront();
                //        break;
                //    }
                case "G.R #":
                    {
                        //numUpDownMax.Maximum = EdoftExpress.GlobalVariabel.MaxGRNOF;
                        // numUpDownMax.Value = EdoftExpress.GlobalVariabel.MaxGRNOF;
                        //  numUpDownMin.Maximum = numUpDownMax.Value - 1;
                        panInteger.Visible = true;
                        panInteger.BringToFront();
                        break;
                    }

                case "Amount":
                    {
                        numUpDownMax.Maximum = EdoftExpress.GlobalVariabel.MaxAmount;
                        numUpDownMax.Value = EdoftExpress.GlobalVariabel.MaxAmount;
                        numUpDownMin.Maximum = numUpDownMax.Value - 1;
                        panInteger.Visible = true;
                        panInteger.BringToFront();
                        break;
                    }
                case "Starting Date":
                    {
                        penDateFind.BringToFront();
                        penDateFind.Visible = true; break;


                    }
                case "Ending Date":
                    {
                        penDateFind.BringToFront();
                        penDateFind.Visible = true; break;

                    }
                case "Date of Birth":
                    {
                        penDateFind.BringToFront();
                        penDateFind.Visible = true; break;

                    }

                default:
                    penDateFind.Visible = false;
                    panInteger.Visible = false; break;
            }

        }

        private void btnUserRightTask_Click(object sender, EventArgs e) //this is UserGroupTask Button
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageUserGroupGrid), this, ref objForm);
            AddItem();

        }


        private void btnSessionTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSessionGrid), this, ref objForm);


        }

        private void mnuInstituteList_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ComboIndex = 0;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageReports), this, ref objForm);


        }

        private void mnuUserList_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ComboIndex = 1;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageReports), this, ref objForm);


        }

        private void mnuEmployeeList_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ComboIndex = 2;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageReports), this, ref objForm);

        }

        private void mnuStudentList_Click(object sender, EventArgs e)
        {

            EdoftExpress.Utility.GUIUtility.ComboIndex = 3;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageReports), this, ref objForm);


        }





        private void btnBuildingTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBuildingsGrid), this, ref objForm);
        }

        private void btnFloorSubtask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFloorGrid), this, ref objForm);
        }

        private void btnRoomSubTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageRoomGrid), this, ref objForm);
        }

        private void btnDepartmentTask_Click_1(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageDepartmentGrid), this, ref objForm);
        }

        private void mnuFloor_Click(object sender, EventArgs e)
        {
            DashBoard.Close();
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFloorGrid), this, ref objForm);
            penSubtask.Visible = true;
            penSubtaskInstitute.BringToFront();
            // AddItem();
        }

        private void mnuRoom_Click(object sender, EventArgs e)
        {
            DashBoard.Close();
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageRoomGrid), this, ref objForm);
            penSubtask.Visible = true;
            penSubtaskInstitute.BringToFront();
            AddItem();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            switch (EdoftExpress.Utility.GUIUtility.FormOpen)
            {
                case 1:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageInstituteDetail), this, ref objForm);
                    break;

                case 2:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBranchDetail), this, ref objForm);
                    break;
                case 3:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageClassDetail), this, ref objForm);
                    break;
                case 4:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSectionDetail), this, ref objForm);
                    break;
                case 5:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBuildingDetail), this, ref objForm);
                    break;
                case 6:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSessionDetail), this, ref objForm);
                    break;
                case 7:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFloorDetail), this, ref objForm);
                    break;

                case 8:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageRoomDetail), this, ref objForm);
                    break;
                case 9:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), this, ref objForm);
                    break;
                case 10:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesTypeDetail), this, ref objForm);
                    break;
                case 11:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManagePaymentTypeDetail), this, ref objForm);
                    break;
                case 12:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAdmissionTypeDetail), this, ref objForm);
                    break;
                case 13:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    frmPopUpSearch objfrmPopUpSearch = new frmPopUpSearch();
                    objfrmPopUpSearch.ShowDialog();
                    break;
                case 14:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesScheduleDetail), this, ref objForm);
                    break;
                case 16:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), this, ref objForm);
                    break;
                case 17:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageDepartmentDetail), this, ref objForm);
                    break;
                case 18:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSubject), this, ref objForm);
                    break;
                case 19:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageUserDetail), this, ref objForm);
                    break;
                case 20:
                    EdoftExpress.GlobalVariabel.SelectedRowId = 0;
                    EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageUserGroupDetail), this, ref objForm);
                    break;
                default:
                    {
                        break;
                    }
            }

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {
                switch (EdoftExpress.Utility.GUIUtility.FormOpen)
                {
                    case 1:

                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageInstituteDetail), this, ref objForm);
                        break;

                    case 2:

                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBranchDetail), this, ref objForm);
                        break;
                    case 3:

                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageClassDetail), this, ref objForm);
                        break;
                    case 4:

                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSectionDetail), this, ref objForm);
                        break;
                    case 5:

                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBuildingDetail), this, ref objForm);
                        break;
                    case 6:

                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBuildingDetail), this, ref objForm);
                        break;
                    case 7:

                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFloorDetail), this, ref objForm);
                        break;

                    case 8:

                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageRoomDetail), this, ref objForm);
                        break;
                    case 9:

                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), this, ref objForm);
                        break;
                    case 10:
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesTypeDetail), this, ref objForm);
                        break;

                    case 11:
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManagePaymentTypeDetail), this, ref objForm);
                        break;
                    case 12:
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAdmissionTypeDetail), this, ref objForm);
                        break;
                    case 14:
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesScheduleDetail), this, ref objForm);
                        break;
                    case 16:
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), this, ref objForm);
                        break;
                    case 17:
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageDepartmentDetail), this, ref objForm);
                        break;
                    case 18:
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSubject), this, ref objForm);
                        break;
                    default:
                        {
                            break;
                        }
                }
            }

            else
            {

                MessageBox.Show("There is no any row selected.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {


                frmTemplateGrid objGrid = new frmTemplateGrid();
                DomainContext objContextI = new DomainContext(new ManageInstitute());
                DomainContext objContextS = new DomainContext(new ManageStudent());
                DomainContext objContextE = new DomainContext(new ManageEmployee());
                //if (objGrid.grdMain.RowCount >= 0)
                {
                    switch (EdoftExpress.Utility.GUIUtility.FormOpen)
                    {
                        case 1:
                            objContextI.AddField(EntityMapper.School.SCHOOLID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOL_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertSchool());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.YES);
                                    MessageBox.Show("Deleted successfully");
                                    mnuInstitute1_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;

                        case 2:

                            objContextI.AddField(EntityMapper.Branch.BRANCHID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertBranch());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.YES);
                                    MessageBox.Show("Deleted successfully");
                                    mnuBranch_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;
                        case 3:

                            objContextI.AddField(EntityMapper.Classes.CLASSESID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASS_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertClass());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.YES);
                                    MessageBox.Show("Deleted successfully");
                                    mnuClass_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;
                        case 4:

                            objContextI.AddField(EntityMapper.Section.SECTIONID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertSection());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.NO);
                                    MessageBox.Show("Deleted successfully");
                                    mnuSection_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;
                        case 5:

                            objContextI.AddField(EntityMapper.Building.BUILDINGID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.BUILDING, DomainMapper.GET_BUILDING_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertBuilding());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.NO);
                                    MessageBox.Show("Deleted successfully");
                                    mnuDepartment_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;
                        case 6:

                            objContextI.AddField(EntityMapper.Session.SESSIONID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertSession());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.YES);
                                    MessageBox.Show("Deleted successfully", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    sessionToolStripMenuItem_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;
                        case 7:


                            objContextI.AddField(EntityMapper.Floor.FLOORID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.FLOOR, DomainMapper.GET_FLOOR_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertFloor());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.YES);
                                    MessageBox.Show("Deleted successfully");
                                    mnuFloor_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;

                        case 8:


                            objContextI.AddField(EntityMapper.Room.ROOMID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.ROOM, DomainMapper.GET_ROOM_BY_ID);
                            //  EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageRoomDetail), this, ref objForm);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertRoom());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.NO);
                                    MessageBox.Show("Deleted successfully");
                                    mnuRoom_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;
                        case 9:


                            objContextS.AddField(EntityMapper.StudentProfile.STUDENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextS.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_ID);

                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextS.AddDeleteEntity(objContextS.BusinessObject.DataList[0].ConvertStudentProfile());
                                    objContextS.Submit();
                                    objContextS.Delete(UseTransaction.NO);
                                    MessageBox.Show("Deleted successfully");
                                    tmnuStdGridView_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this record unless  remove this student from fees record.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;
                        case 10:
                            //   EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesTypeDetail), this, ref objForm);
                            objContextI.AddField(EntityMapper.FeesType.FEESTYPEID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertFeesType());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.YES);
                                    MessageBox.Show("Deleted successfully");
                                    mnuFeesType_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;

                        case 11:
                            //  EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManagePaymentTypeDetail), this, ref objForm);
                            objContextI.AddField(EntityMapper.PaymentType.PAYMENTTYPEID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.PAYMENTTYPE, DomainMapper.GET_PAYMENTTYPE_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertPaymentType());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.YES);
                                    MessageBox.Show("Deleted successfully");
                                    mnuPaymentType_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;
                        case 12:
                            objContextI.AddField(EntityMapper.AdmissionType.ADMISSIONTYPEID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.ADMISSIONTYPE, DomainMapper.GET_ADMISSIONTYPE_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertAdmissionType());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.YES);
                                    MessageBox.Show("Deleted successfully");
                                    mnuAdmissionType_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;
                        case 14:
                            objContextI.AddField(EntityMapper.FeesSchedule.FEESSCHEDULEID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.FEESSCHEDULE, DomainMapper.GET_FEESSCHEDULE_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertFeesSchedule());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.YES);
                                    MessageBox.Show("Deleted successfully");
                                    feeScheduleToolStripMenuItem_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;

                        case 16:
                            objContextE.AddField(EntityMapper.Employee.EMPLOYEEID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextE.Load(EntityMapper.Entities.EMPLOYEE, DomainMapper.GET_EMPLOYEE_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextE.AddDeleteEntity(objContextE.BusinessObject.DataList[0].ConvertEmployee());
                                    objContextE.Submit();
                                    objContextE.Delete(UseTransaction.YES);
                                    MessageBox.Show("Deleted successfully");
                                    tmnuEmpGridView_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;

                        case 17:
                            objContextI.AddField(EntityMapper.Department.DEPARTMENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.DEPARTMENT, DomainMapper.GET_DEPARTMENT_BY_ID);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertDepartment());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.YES);
                                    MessageBox.Show("Deleted successfully");
                                    departmentToolStripMenuItem_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;


                        case 18:
                            objContextI.AddField(EntityMapper.Subject.SUBJECTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                            objContextI.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_ID1);
                            if (MessageBox.Show("Do you want to delete record? ", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {

                                try
                                {
                                    objContextI.AddDeleteEntity(objContextI.BusinessObject.DataList[0].ConvertSubject());
                                    objContextI.Submit();
                                    objContextI.Delete(UseTransaction.YES);
                                    MessageBox.Show("Deleted successfully");
                                    subjectToolStripMenuItem_Click(sender, e);

                                }
                                catch (SqlException ex)
                                {
                                    switch (ex.Number)
                                    {
                                        case 547:
                                            MessageBox.Show("You can't delete this  record ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                            break;
                                        default:
                                            MessageBox.Show(ex.Message);
                                            break;
                                    }
                                }
                            }
                            break;
                        default:
                            {
                                break;
                            }
                    }
                }
            }

            else
            {

                MessageBox.Show("There is no any row selected.");
            }
        }
        private void tmnuStdAttendance_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.tab = 6;
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), this, ref objForm);
        }





        private void mnuAbout_Click(object sender, EventArgs e)
        {
            //DateTime month = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day);

            //MessageBox.Show("" + month.ToString("MMMM"));
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmAboutBox), this, ref objForm);
        }



        private void btn_Click(object sender, EventArgs e)
        {

           // DashBoard.Close();
            Button btnTemp = (Button)sender;

            foreach (Control ctrDash in penSide.Controls)
            {
                foreach (Control ctrSplit in ctrDash.Controls)
                {
                    foreach (Control ctrButton in ctrSplit.Controls)
                    {

                        ctrButton.Tag = "0";
                        ctrButton.BackgroundImage = global::EdoftExpress.Properties.Resources.btn3;
                    }
                }
            }
            btnTemp.Tag = "1";
            btnTemp.BackgroundImage = global::EdoftExpress.Properties.Resources.btn1;
            switch (btnTemp.Name)
            {
                case "btnDashInstitute":
                    {
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmInstituteDashBoard), this, ref objForm);
                        break;
                    }
                case "btnDashUser":
                    {
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmUserDashBoard), this, ref objForm);
                        break;
                    }
                case "btnDashStudent":
                    {
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmStudentDashBoard), this, ref objForm);
                        break;
                    }

                case "btnDashEmployee":
                    {
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmEmployeeDashBoard), this, ref objForm);
                        break;
                    }
                case "btnDashFees":
                    {
                       // EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmFeesDashBoard), this, ref objForm);
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmFeesManagement), this, ref objForm);
                        break;
                    }
                case "btnDashResults":
                    {
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmResultsDashBoard), this, ref objForm);
                        break;
                    }
                case "btnDashReports":
                    {
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageReports), this, ref objForm);
                        break;
                    }
                case "btnDashBoard":
                    {
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmDashBoard), this, ref objForm);
                        break;
                    }
                case "btnDashAttendance":
                    {
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStdDailyAttendanceGrid), this, ref objForm);
                        break;
                    }
                case "btnDashTimeTable":
                    {
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmPopUpSchool), this, ref objForm);
                        break;
                    }
                case "btnNotice":
                    {
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmNoticesDashBoard), this, ref objForm);
                        break;
                    }

                default:
                    {
                        break;
                    }
            }

            cmbFind.Items.Clear();



        }
        private void btn_MouseEnter(object sender, EventArgs e)
        {
            Button btnTemp = (Button)sender;
            if (btnTemp.Tag != "1")

            { btnTemp.BackgroundImage = global::EdoftExpress.Properties.Resources.btn2; }

        }

        private void btn_MouseLeave(object sender, EventArgs e)
        {
            Button btnTemp = (Button)sender;
            if (btnTemp.Tag != "1")
            {
                btnTemp.BackgroundImage = global::EdoftExpress.Properties.Resources.btn3;
            }
        }

        private void feeScheduleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(FrmManageFeesScheduleGrid), this, ref objForm);
        }

        private void btnFeesSchedule_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(FrmManageFeesScheduleGrid), this, ref objForm);
        }

        private void sessionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DashBoard.Close();
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSessionGrid), this, ref objForm);
            penSubtask.Visible = true;
            penSubtaskInstitute.BringToFront();
            AddItem();
        }

        private void btnFind_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            switch (EdoftExpress.Utility.GUIUtility.FormOpen)
            {
                case 1:

                    frmManageInstituteGrid objfrmI = (frmManageInstituteGrid)Application.OpenForms["frmManageInstituteGrid"];

                    objContext.AddField(EntityMapper.School.NAME, txtLookFor.Text);
                    objfrmI.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOL_BY_NAME);
                    break;

                case 2:
                    MessageBox.Show("Branch");
                    break;
                case 3:
                    MessageBox.Show("Class");
                    break;
                case 4:
                    MessageBox.Show("Section");
                    break;

            }
        }

        private void txtLookFor_TextChanged(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            switch (EdoftExpress.Utility.GUIUtility.FormOpen)
            {
                case 1:

                    frmManageInstituteGrid objfrmI = (frmManageInstituteGrid)Application.OpenForms["frmManageInstituteGrid"];
                    switch (cmbFind.Text)
                    {
                        case "Institute Name":
                            objContext.AddField(EntityMapper.School.NAME, txtLookFor.Text);
                            objfrmI.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOL_BY_NAME);
                            break;
                        case "Website":
                            objContext.AddField(EntityMapper.School.WEBSITE, txtLookFor.Text);
                            objfrmI.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOL_BY_WEBSITE);
                            break;
                        case "Phone":
                            objContext.AddField(EntityMapper.School.PHONENO1, txtLookFor.Text);
                            objfrmI.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOL_BY_PHONE);
                            break;
                        case "Email":
                            objContext.AddField(EntityMapper.School.EMAIL, txtLookFor.Text);
                            objfrmI.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOL_BY_EMAIL);
                            break;

                    }


                    break;




                case 2:
                    {
                        frmManageBranchGrid objfrmB = (frmManageBranchGrid)Application.OpenForms["frmManageBranchGrid"];
                        switch (cmbFind.Text)
                        {

                            case "Branch Name":
                                objContext.AddField(EntityMapper.Branch.BRANCHNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_BRANCHNAME);
                                break;
                            case "Institute Name":
                                objContext.AddField(EntityMapper.Branch.BRANCHNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_SCHOOLNAME);
                                break;
                        }
                    }
                    break;
                case 3:
                    {
                        frmManageClassGrid objfrmB = (frmManageClassGrid)Application.OpenForms["frmManageClassGrid"];
                        switch (cmbFind.Text)
                        {
                            case "Class":
                                objContext.AddField(EntityMapper.Classes.CLASSNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASS_BY_CLASSNAME);
                                break;

                            case "Branch Name":
                                objContext.AddField(EntityMapper.Classes.CLASSNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASS_BY_BRANCHNAME);
                                break;
                            case "Institute Name":
                                objContext.AddField(EntityMapper.Classes.CLASSNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASS_BY_SCHOOLNAME);
                                break;

                        }
                    }
                    break;
                case 4:
                    {
                        frmManageSectionGrid objfrmB = (frmManageSectionGrid)Application.OpenForms["frmManageSectionGrid"];
                        switch (cmbFind.Text)
                        {
                            case "Section":
                                objContext.AddField(EntityMapper.Section.SECTIONNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_SECTIONNAME);
                                break;
                            case "Class":
                                objContext.AddField(EntityMapper.Section.SECTIONNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_CLASSNAME);
                                break;

                            case "Branch Name":
                                objContext.AddField(EntityMapper.Section.SECTIONNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_BRANCHNAME);
                                break;
                            case "Institute Name":
                                objContext.AddField(EntityMapper.Section.SECTIONNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SECTION, DomainMapper.GET_SECTION_BY_SCHOOLNAME);
                                break;
                        }
                    }
                    break;
                case 5:
                    {
                        frmManageBuildingsGrid objfrmB = (frmManageBuildingsGrid)Application.OpenForms["frmManageBuildingsGrid"];
                        switch (cmbFind.Text)
                        {
                            case "Building Name":
                                objContext.AddField(EntityMapper.Building.BUILDINGNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.BUILDING, DomainMapper.GET_BUILDING_BY_BUILDINGNAME);
                                break;

                            case "Branch Name":
                                objContext.AddField(EntityMapper.Building.BUILDINGNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.BUILDING, DomainMapper.GET_BUILDING_BY_BRANCHNAME);
                                break;
                            case "Institute Name":
                                objContext.AddField(EntityMapper.Building.BUILDINGNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.BUILDING, DomainMapper.GET_BUILDING_BY_SCHOOLNAME);
                                break;
                        }
                    }
                    break;
                case 7:
                    {
                        frmManageFloorGrid objfrmB = (frmManageFloorGrid)Application.OpenForms["frmManageFloorGrid"];
                        switch (cmbFind.Text)
                        {
                            case "Floor":
                                objContext.AddField(EntityMapper.Floor.FLOORNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FLOOR, DomainMapper.GET_FLOOR_BY_FLOORNAME);
                                break;
                            case "Building Name":
                                objContext.AddField(EntityMapper.Floor.FLOORNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FLOOR, DomainMapper.GET_FLOOR_BY_BUILDINGNAME);
                                break;

                            case "Branch Name":
                                objContext.AddField(EntityMapper.Floor.FLOORNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FLOOR, DomainMapper.GET_FLOOR_BY_BRANCHNAME); break;
                            case "Institute Name":
                                objContext.AddField(EntityMapper.Floor.FLOORNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FLOOR, DomainMapper.GET_FLOOR_BY_SCHOOLNAME); break;
                        }
                    }
                    break;
                case 8:
                    {
                        frmManageRoomGrid objfrmB = (frmManageRoomGrid)Application.OpenForms["frmManageRoomGrid"];
                        switch (cmbFind.Text)
                        {
                            case "Room":
                                objContext.AddField(EntityMapper.Room.ROOMNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.ROOM, DomainMapper.GET_ROOM_BY_ROOMNAME);
                                break;
                            case "Floor":
                                objContext.AddField(EntityMapper.Room.ROOMNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.ROOM, DomainMapper.GET_ROOM_BY_FLOORNAME);
                                break;
                            case "Building Name":
                                objContext.AddField(EntityMapper.Room.ROOMNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.ROOM, DomainMapper.GET_ROOM_BY_BUILDINGNAME);
                                break;

                            case "Branch Name":
                                objContext.AddField(EntityMapper.Room.ROOMNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.ROOM, DomainMapper.GET_ROOM_BY_BRANCHNAME);
                                break;
                            case "Institute Name":
                                objContext.AddField(EntityMapper.Room.ROOMNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.ROOM, DomainMapper.GET_ROOM_BY_SCHOOLNAME);
                                break;
                        }
                    }
                    break;
                case 6:
                    {
                        frmManageSessionGrid objfrmB = (frmManageSessionGrid)Application.OpenForms["frmManageSessionGrid"];
                        switch (cmbFind.Text)
                        {

                            case "Session":
                                objContext.AddField(EntityMapper.Session.DESCRIPTION, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_SESSION);
                                break;
                            case "Year":
                                objContext.AddField(EntityMapper.Session.DESCRIPTION, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_YEAR);
                                break;

                            case "Branch Name":
                                objContext.AddField(EntityMapper.Session.DESCRIPTION, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_BRANCHNAME);
                                break;
                            case "Institute Name":
                                objContext.AddField(EntityMapper.Session.DESCRIPTION, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_SCHOOLNAME);
                                break;
                        }
                    }
                    break;
                case 13:
                    {
                        try
                        {
                            frmManageFeesGrid objfrmB = (frmManageFeesGrid)Application.OpenForms["frmManageFeesGrid"];
                            switch (cmbFind.Text)
                            {
                                //case "Reciept No":
                                //    objContext.AddField(EntityMapper.FeesManagement.DESCRIPTION, txtLookFor.Text);
                                //    objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENT_BY_RECIEPTNO);
                                //    break;
                                case "Payment Date":
                                    objContext.AddField(EntityMapper.FeesManagement.DESCRIPTION, txtLookFor.Text);
                                    objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENT_BY_PAYMENTDATE);
                                    break;
                                case "Depositer Name":
                                    objContext.AddField(EntityMapper.FeesManagement.DESCRIPTION, txtLookFor.Text);
                                    objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENT_BY_DEPOSITORNAME);
                                    break;
                                //case "G.R No":
                                //    objContext.AddField(EntityMapper.FeesManagement.DESCRIPTION, txtLookFor.Text);
                                //    objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENT_BY_GRNOF);
                                //    break;

                                case "Branch Name":
                                    objfrmB.grdMain.Columns.Clear(); //objfrmB.grdMain.Rows.Clear();
                                    objContext.AddField(EntityMapper.FeesManagement.DESCRIPTION, txtLookFor.Text);
                                    objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENT_BY_BRANCHNAME);
                                    DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn();
                                    chkCol.HeaderText = "Verify";
                                    chkCol.Width = 40;
                                    objfrmB.grdMain.Columns.Add(chkCol);
                                    objfrmB.grdMain.Columns[0].Visible = false;
                                    objfrmB.grdMain.Columns[10].Visible = false;
                                    objfrmB.grdMain.Columns[1].Width = 80;
                                    objfrmB.grdMain.Columns[4].Width = 50;
                                    for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                                    {
                                        objfrmB.grdMain[11, iLoop].Value = Convert.ToBoolean(objfrmB.grdMain[10, iLoop].Value);

                                    }
                                    objfrmB.grdMain.ReadOnly = true;

                                    break;
                                case "Institute Name":
                                    objfrmB.grdMain.Columns.Clear(); //objfrmB.grdMain.Rows.Clear();
                                    objContext.AddField(EntityMapper.FeesManagement.DESCRIPTION, txtLookFor.Text);
                                    objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENT_BY_SCHOOLNAME);
                                    chkCol = new DataGridViewCheckBoxColumn();
                                    chkCol.HeaderText = "Verify";
                                    chkCol.Width = 40;
                                    objfrmB.grdMain.Columns.Add(chkCol);
                                    objfrmB.grdMain.Columns[0].Visible = false;
                                    objfrmB.grdMain.Columns[10].Visible = false;
                                    objfrmB.grdMain.Columns[1].Width = 80;
                                    objfrmB.grdMain.Columns[4].Width = 50;
                                    for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                                    {
                                        objfrmB.grdMain[11, iLoop].Value = Convert.ToBoolean(objfrmB.grdMain[10, iLoop].Value);

                                    }
                                    objfrmB.grdMain.ReadOnly = true;
                                    break;
                                case "Reciept No":

                                    if (txtLookFor.Text.Length > 0)
                                    {


                                        objfrmB.grdMain.Columns.Clear(); //objfrmB.grdMain.Rows.Clear();
                                        objContext.AddField(EntityMapper.FeesManagement.RECIEPTNO, Convert.ToInt16(txtLookFor.Text));
                                        objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENTS_RNO);
                                        chkCol = new DataGridViewCheckBoxColumn();
                                        chkCol.HeaderText = "Verify";
                                        chkCol.Width = 40;
                                        objfrmB.grdMain.Columns.Add(chkCol);
                                        objfrmB.grdMain.Columns[0].Visible = false;
                                        objfrmB.grdMain.Columns[10].Visible = false;
                                        objfrmB.grdMain.Columns[1].Width = 80;
                                        objfrmB.grdMain.Columns[4].Width = 50;
                                        for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                                        {
                                            objfrmB.grdMain[11, iLoop].Value = Convert.ToBoolean(objfrmB.grdMain[10, iLoop].Value);

                                        }

                                        objfrmB.grdMain.ReadOnly = false;


                                    }

                                    else
                                    {
                                        goto default;
                                    }

                                    break;


                                default:
                                    {

                                        objfrmB.grdMain.Columns.Clear(); //objfrmB.grdMain.Rows.Clear();
                                        objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENTS);
                                        objfrmB.grdMain.ReadOnly = true;

                                        chkCol = new DataGridViewCheckBoxColumn();
                                        chkCol.HeaderText = "Verify";
                                        chkCol.Width = 40;
                                        objfrmB.grdMain.Columns.Add(chkCol);
                                        objfrmB.grdMain.Columns[0].Visible = false;
                                        objfrmB.grdMain.Columns[10].Visible = false;
                                        objfrmB.grdMain.Columns[1].Width = 80;
                                        objfrmB.grdMain.Columns[4].Width = 50;

                                        for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                                        {
                                            objfrmB.grdMain[11, iLoop].Value = Convert.ToBoolean(objfrmB.grdMain[10, iLoop].Value);

                                        }

                                    } break;
                            }

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                        break;
                    }

                case 10:
                    {
                        frmManageFeesTypeGrid objfrmB = (frmManageFeesTypeGrid)Application.OpenForms["frmManageFeesTypeGrid"];
                        switch (cmbFind.Text)
                        {
                            case "Classification":
                                objContext.AddField(EntityMapper.FeesType.DESCRIPTION, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASSIFICATION);
                                break;
                            case "Fees Type":
                                objContext.AddField(EntityMapper.FeesType.DESCRIPTION, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_DESCRIPTION);
                                break;
                            case "Class":
                                objContext.AddField(EntityMapper.FeesType.DESCRIPTION, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS); break;

                            case "Branch Name":
                                objContext.AddField(EntityMapper.FeesManagement.DESCRIPTION, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_BRANCHNAME);
                                break;
                            case "Institute Name":
                                objContext.AddField(EntityMapper.FeesManagement.DESCRIPTION, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_SCHOOLNAME);
                                break;
                        }
                    }
                    break;
                case 11:
                    {
                        frmManagePaymentTypeGrid objfrmB = (frmManagePaymentTypeGrid)Application.OpenForms["frmManagePaymentTypeGrid"];
                        switch (cmbFind.Text)
                        {
                            case "Payment Type":
                                objContext.AddField(EntityMapper.PaymentType.DESCRIPTION, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.PAYMENTTYPE, DomainMapper.GET_PAYMENTTYPE_BY_DESCRIPTION);
                                break;

                        }
                    }
                    break;

                case 14:
                    {
                        FrmManageFeesScheduleGrid objfrmB = (FrmManageFeesScheduleGrid)Application.OpenForms["FrmManageFeesScheduleGrid"];
                        switch (cmbFind.Text)
                        {
                            case "Institute Name":
                                objContext.AddField(EntityMapper.FeesSchedule.YEAR, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESSCHEDULE, DomainMapper.GET_FEESSCHEDULE_BY_SCHOOLNAME);
                                break;
                            case "Branch Name":
                                objContext.AddField(EntityMapper.FeesSchedule.YEAR, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESSCHEDULE, DomainMapper.GET_FEESSCHEDULE_BY_BRANCHNAME);
                                break;
                            case "Class":
                                objContext.AddField(EntityMapper.FeesSchedule.YEAR, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESSCHEDULE, DomainMapper.GET_FEESSCHEDULE_BY_CLASS);
                                break;
                            case "Year":
                                objContext.AddField(EntityMapper.FeesSchedule.YEAR, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESSCHEDULE, DomainMapper.GET_FEESSCHEDULE_BY_YEAR);
                                break;

                        }
                    }
                    break;
                case 9:
                    {
                        frmManageStudentGrid objfrmB = (frmManageStudentGrid)Application.OpenForms["frmManageStudentGrid"];
                        switch (cmbFind.Text)
                        {
                            case "Institute Name":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_INSTITUTENAME);
                                break;
                            case "Branch Name":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_BRANCHNAME);
                                break;
                            case "Class":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_CLASSF);
                                break;
                            case "Section":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_SectionF);
                                break;
                            //case "G.R No":
                            //    objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                            //    objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_GRNOF);
                            //    break;
                            //case "Roll No":
                            //    objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                            //    objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_ROLLNOF);
                            //    break;
                            case "Admission Date":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_ADMISSIONDATE);
                                break;
                            case "Registration Date":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_REGISTRATIONDATE);
                                break;
                            case "First Name":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_FIRSTNAME);
                                break;
                            case "Middle Name":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_MIDDLENAME);
                                break;
                            case "Last Name":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_LASTNAME);
                                break;
                            case "Father Name":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_FATHERNAMEF);
                                break;

                            case "Gender":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_GENDERF);
                                break;
                            case "CNIC":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_CNICF);
                                break;
                            case "Phone No":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_PHONENOF);
                                break;
                            case "Cell No":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_CELLNOF);
                                break;
                            case "Email":
                                objContext.AddField(EntityMapper.StudentProfile.FIRSTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_Email);
                                break;
                        }
                        break;
                    }


                case 18:
                    {
                        frmManageSubjectGrid objfrmB = (frmManageSubjectGrid)Application.OpenForms["frmManageSubjectGrid"];
                        switch (cmbFind.Text)
                        {
                            case "Institute Name":
                                objContext.AddField(EntityMapper.Subject.SUBJECTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_SCHOOLNAME);
                                break;
                            case "Branch Name":
                                objContext.AddField(EntityMapper.Subject.SUBJECTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_BRANCHNAME);
                                break;
                            case "Class":
                                objContext.AddField(EntityMapper.Subject.SUBJECTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_CLASSNAME);
                                break;
                            case "Subject":
                                objContext.AddField(EntityMapper.Subject.SUBJECTNAME, txtLookFor.Text);
                                objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SUBJECT, DomainMapper.GET_SUBJECT_BY_SUBJECTNAME);
                                break;

                        }
                    }
                    break;







            }
        }

        private void numUpDownMax_ValueChanged(object sender, EventArgs e)
        {

            DomainContext objContext = new DomainContext(new ManageInstitute());


            switch (EdoftExpress.Utility.GUIUtility.FormOpen)
            {
                case 3:
                    {


                        frmManageClassGrid objfrmC = (frmManageClassGrid)Application.OpenForms["frmManageClassGrid"];

                        switch (cmbFind.Text)
                        {

                            case "No of Student/Class":

                                objContext.AddField(EntityMapper.Classes.TOTALNOOFSTUDENTS, numUpDownMax.Value + 1);
                                objContext.AddField(EntityMapper.Classes.TOTALNOOFSECTIONS, numUpDownMin.Value - 1);
                                objfrmC.grdMain.DataSource = objContext.Load(EntityMapper.Entities.CLASS, DomainMapper.GET_CLASS_BY_RANGE);


                                break;

                        }
                    }
                    break;
                case 8:
                    {


                        frmManageRoomGrid objfrmC = (frmManageRoomGrid)Application.OpenForms["frmManageRoomGrid"];

                        switch (cmbFind.Text)
                        {

                            case "Seating Capacity":

                                objContext.AddField(EntityMapper.Room.TOTALNOOFSEATS, numUpDownMax.Value + 1);
                                objContext.AddField(EntityMapper.Room.SEATINGCAPACITY, numUpDownMin.Value - 1);
                                objfrmC.grdMain.DataSource = objContext.Load(EntityMapper.Entities.ROOM, DomainMapper.GET_ROOM_BY_CAPACITYRANGE);


                                break;
                            case "Toatal No. of Seats":

                                objContext.AddField(EntityMapper.Room.TOTALNOOFSEATS, numUpDownMax.Value + 1);
                                objContext.AddField(EntityMapper.Room.SEATINGCAPACITY, numUpDownMin.Value - 1);
                                objfrmC.grdMain.DataSource = objContext.Load(EntityMapper.Entities.ROOM, DomainMapper.GET_ROOM_BY_SEATSRANGE);


                                break;


                        }
                    }
                    break;
                case 9:
                    {


                        frmManageStudentGrid objfrmS = (frmManageStudentGrid)Application.OpenForms["frmManageStudentGrid"];

                        switch (cmbFind.Text)
                        {

                            case "Roll No":

                                objContext.AddField(EntityMapper.StudentProfile.ROLLNO, numUpDownMax.Value + 1);
                                objContext.AddField(EntityMapper.StudentProfile.GENERALREGISTRATIONNO, numUpDownMin.Value - 1);
                                objfrmS.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_ROLLNORANGE);


                                break;
                            case "G.R No":

                                objContext.AddField(EntityMapper.StudentProfile.ROLLNO, numUpDownMax.Value + 1);
                                objContext.AddField(EntityMapper.StudentProfile.GENERALREGISTRATIONNO, numUpDownMin.Value - 1);
                                objfrmS.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_GRNORANGE);


                                break;


                        }
                    }
                    break;
                case 13:
                    {


                        frmManageFeesGrid objfrmS = (frmManageFeesGrid)Application.OpenForms["frmManageFeesGrid"];

                        switch (cmbFind.Text)
                        {

                            case "Reciept No":

                                objContext.AddField(EntityMapper.FeesManagement.RECIEPTNO, numUpDownMax.Value + 1);
                                objContext.AddField(EntityMapper.FeesManagement.GENERALREGISTRATIONNO, numUpDownMin.Value - 1);
                                objfrmS.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_FEESMANAGEMENT_BY_RECIEPTNORANGE);


                                break;
                            //case "G.R #":

                            //    objContext.AddField(EntityMapper.FeesManagement.RECIEPTNO, numUpDownMax.Value + 1);
                            //    objContext.AddField(EntityMapper.FeesManagement.GENERALREGISTRATIONNO, numUpDownMin.Value - 1);
                            //    objfrmS.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_FEESMANAGEMENT_BY_GRNORANGE);


                            //    break;


                        }
                    }
                    break;
                case 10:
                    {


                        frmManageFeesTypeGrid objfrmS = (frmManageFeesTypeGrid)Application.OpenForms["frmManageFeesTypeGrid"];

                        switch (cmbFind.Text)
                        {

                            case "Amount":

                                objContext.AddField(EntityMapper.FeesType.AMOUNT, numUpDownMax.Value + 1);
                                objContext.AddField(EntityMapper.FeesType.FEESTYPEID, numUpDownMin.Value - 1);
                                objfrmS.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_AMOUNTRANGE);


                                break;



                        }
                    }
                    break;
            }





        }

        private void llblFind_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            switch (EdoftExpress.Utility.GUIUtility.FormOpen)
            {
                case 6:

                    frmManageSessionGrid objfrmI = (frmManageSessionGrid)Application.OpenForms["frmManageSessionGrid"];
                    switch (cmbFind.Text)
                    {
                        case "Starting Date":
                            objContext.AddField(EntityMapper.Session.STARTDATE, dtpkFind.Value);
                            objContext.AddField(EntityMapper.Session.ENDDATE, dtpkFindTo.Value);
                            objfrmI.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_STARTINGDATERANGE);
                            break;

                        case "Ending Date":
                            objContext.AddField(EntityMapper.Session.STARTDATE, dtpkFind.Value);
                            objContext.AddField(EntityMapper.Session.ENDDATE, dtpkFindTo.Value);
                            objfrmI.grdMain.DataSource = objContext.Load(EntityMapper.Entities.SESSION, DomainMapper.GET_SESSION_BY_ENDINGDATERANGE);
                            break;
                    }
                    break;

                case 9:

                    frmManageStudentGrid objfrmS = (frmManageStudentGrid)Application.OpenForms["frmManageStudentGrid"];
                    switch (cmbFind.Text)
                    {
                        case "Admission Date":
                            objContext.AddField(EntityMapper.StudentProfile.ADMISSIONDATE, dtpkFind.Value);
                            objContext.AddField(EntityMapper.StudentProfile.REGISTRATIONDATE, dtpkFindTo.Value);
                            objfrmS.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_ADMISSIONDATERANGE);
                            break;

                        case "Registration Date":
                            objContext.AddField(EntityMapper.StudentProfile.ADMISSIONDATE, dtpkFind.Value);
                            objContext.AddField(EntityMapper.StudentProfile.REGISTRATIONDATE, dtpkFindTo.Value);
                            objfrmS.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_REGISTRATIONDATERANGE);
                            break;
                        case "Date of Birth":
                            objContext.AddField(EntityMapper.StudentProfile.ADMISSIONDATE, dtpkFind.Value);
                            objContext.AddField(EntityMapper.StudentProfile.REGISTRATIONDATE, dtpkFindTo.Value);
                            objfrmS.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_DOBRANGE);
                            break;
                    }
                    break;
                case 13:

                    frmManageFeesGrid objfrmF = (frmManageFeesGrid)Application.OpenForms["frmManageFeesGrid"];
                    switch (cmbFind.Text)
                    {
                        case "Payment Date":

                            objContext.AddField(EntityMapper.FeesManagement.PAYMENTDATE, dtpkFind.Value);
                            objContext.AddField(EntityMapper.FeesManagement.MODIFIEDON, dtpkFindTo.Value);
                            objfrmF.grdMain.Columns.Clear();
                            objfrmF.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENT_BY_PAYMENTDATERANGE);
                            objfrmF.grdMain.ReadOnly = true;
                            //objfrmB.grdMain.Rows.Clear();
                            DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn();
                            chkCol.HeaderText = "Verify";
                            chkCol.Width = 40;
                            objfrmF.grdMain.Columns.Add(chkCol);
                            objfrmF.grdMain.Columns[0].Visible = false;
                            objfrmF.grdMain.Columns[10].Visible = false;
                            objfrmF.grdMain.Columns[1].Width = 80;
                            objfrmF.grdMain.Columns[4].Width = 50;
                            for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                            {
                                objfrmF.grdMain[11, iLoop].Value = Convert.ToBoolean(objfrmF.grdMain[10, iLoop].Value);

                            }


                            break;

                    }
                    break;
            }
        }

        private void departmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DashBoard.Close();
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageDepartmentGrid), this, ref objForm);
            penSubtask.Visible = true;
            penSubtaskInstitute.BringToFront();
            AddItem();
        }

        private void btnInstituteSubtask_Click(object sender, EventArgs e)
        {
            frmMainTimetable objFrm = new frmMainTimetable();
            objFrm.tbcMain.SelectedIndex = 0;
        }

        private void btnSectionSubtask_Click(object sender, EventArgs e)
        {
            frmMainTimetable objFrm = new frmMainTimetable();
            objFrm.tbcMain.SelectedIndex = 1;
        }

        private void subjectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DashBoard.Close();
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSubjectGrid), this, ref objForm);
            penSubtask.Visible = true;
            penSubtaskInstitute.BringToFront();
            AddItem();
        }

        private void btnSubjectTask_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSubjectGrid), this, ref objForm);
            AddItem();
        }

        private void lblFindRange_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {


            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {


                switch (EdoftExpress.Utility.GUIUtility.FormOpen)
                {

                    case 1:
                        {
                            frmManageFeesGrid objfrmB = (frmManageFeesGrid)Application.OpenForms["frmManageFeesGrid"];
                            objfrmB.grdMain.Columns.Clear();
                            objContext.AddField(EntityMapper.FeesManagement.RECIEPTNO, numUpDownMax.Value + 1);
                            objContext.AddField(EntityMapper.FeesManagement.GENERALREGISTRATIONNO, numUpDownMin.Value - 1);
                            objfrmB.grdMain.DataSource = objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENT_BY_GRNORANGE);
                            objfrmB.grdMain.ReadOnly = true;
                            //objfrmB.grdMain.Rows.Clear();
                            DataGridViewCheckBoxColumn chkCol = new DataGridViewCheckBoxColumn();
                            chkCol.HeaderText = "Verify";
                            chkCol.Width = 40;
                            objfrmB.grdMain.Columns.Add(chkCol);
                            objfrmB.grdMain.Columns[0].Visible = false;
                            objfrmB.grdMain.Columns[10].Visible = false;
                            objfrmB.grdMain.Columns[1].Width = 80;
                            objfrmB.grdMain.Columns[4].Width = 50;
                            for (int iLoop = 0; iLoop < objContext.BusinessObject.DataList.Count; iLoop++)
                            {
                                objfrmB.grdMain[11, iLoop].Value = Convert.ToBoolean(objfrmB.grdMain[10, iLoop].Value);

                            }

                            break;
                        }


                    case 9:
                        {
                            numUpDownMax_ValueChanged(sender, e);

                            //frmManageStudentGrid objfrmS = (frmManageStudentGrid)Application.OpenForms["frmManageStudentGrid"];
                            //objContext.AddField(EntityMapper.StudentProfile.GENERALREGISTRATIONNO, Convert.ToString(numUpDownMax.Value));
                            //objContext.AddField(EntityMapper.StudentProfile.REGISTRATIONDATE, dtpkFindTo.Value);
                            //objfrmS.grdMain.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_ADMISSIONDATERANGE);


                            break;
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

        private void mnuDashBoard_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmDashBoard), this, ref objForm);
        }

        private void mnuTimetablet_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmPopUpSchool), this, ref objForm);
        }

        private void noticesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmFeeNotices objForm1 = new frmFeeNotices();
                objForm1.btnMainBar.Text = "Notices";
                objForm1.lblFeesNotice.Text = "Notices";
                objForm1.MdiParent = this;
                objForm1.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void circularToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmFeeNotices objForm1 = new frmFeeNotices();
                objForm1.btnMainBar.Text = "Circular";
                objForm1.lblFeesNotice.Text = "Circular";
                objForm1.tbpNotice1.Text = "Circular";
                objForm1.MdiParent = this;
                objForm1.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void letterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                frmFeeReminderLetter objForm1 = new frmFeeReminderLetter();
                objForm1.btnMainBar.Text = "Letter";
                objForm1.lblAddNewLetter.Text = "Letter";
                objForm1.MdiParent = this;
                objForm1.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void mnuHelp_Click(object sender, EventArgs e)
        {

        }

        private void mnuFeesManagement_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmFeesManagement), this, ref objForm);
                  
        }





    }
}
