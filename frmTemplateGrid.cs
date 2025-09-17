using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DataLayer;
using DomainLayer;
using Utility;

namespace EdoftExpress
{
    public partial class frmTemplateGrid : Form
    {
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
      
        protected Form _Parent;
        protected string _FormName;
        public frmTemplateGrid()
        {
            InitializeComponent();// EdoftExpress.Utility.GUIUtility.Box = 0; objfrm.penDateFind.Visible = false;
          //objfrm.spltPanelMiddle.Panel2Collapsed = false;
        }
      
        protected string GetColumns()
        {
            string strValue = string.Empty;
            for (int iLoop = 0; iLoop <= grdMain.Columns.Count - 1; iLoop++)
            {

                if (iLoop == grdMain.Columns.Count - 1)
                {
                    strValue = strValue + grdMain.Columns[iLoop].Name.ToString();


                }
                else
                {
                    strValue = strValue + grdMain.Columns[iLoop].Name.ToString() + ",";
             
                }
            }
            return strValue;
                    
        }

        private void grdMain_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        { 
        }

        private void grdMain_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            Form objForm;
           
            if (e.RowIndex != -1)
            {
                switch (_FormName)
                {
                    case "frmManageInstituteGrid":
                        objForm = new frmManageInstituteGrid();
                        EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageInstituteDetail), _Parent, ref objForm);
                        
                        break;
                    case "frmManageStudentGrid":
                        objForm = new frmManageStudentGrid();
                        EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), _Parent, ref objForm);
                        
                        break;
                    case "frmManageEmployeeGrid":
                        objForm = new frmManageEmployeeGrid();
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageEmployeeDetail), _Parent, ref objForm);
                        
                        break;
                   
                    case "frmManageFeesGrid":
                        objForm = new frmManageFeesDetail();
                        EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                       // EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesDetail), _Parent, ref objForm);
                        objForm.ShowDialog();
                        break;
                    case "frmManageBranchGrid":
                        objForm = new frmManageBranchGrid();
                        EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBranchDetail), _Parent, ref objForm);
                        
                        break;
                    case "frmManageDepartmentGrid":
                        objForm = new frmManageDepartmentGrid();
                        EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageDepartmentDetail), _Parent, ref objForm);
                       
                        break;
                    case "frmManageSectionGrid":
                        objForm = new frmManageSectionGrid();
                        EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSectionDetail), _Parent, ref objForm);
                     
                        break;
                    case "frmManageClassGrid":
                        objForm = new frmManageClassGrid();
                        EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageClassDetail), _Parent, ref objForm);
                        
                        break;
                    case "frmManageAdmissionTypeGrid":
                        objForm = new frmManageAdmissionTypeGrid();
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAdmissionTypeDetail), _Parent, ref objForm);
                        
                        break;
                    case "frmManageLeaveTypeGrid":
                        objForm = new frmManageLeaveTypeGrid();
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageLeaveTypeDetail), _Parent, ref objForm);
                       
                       break;
                    case "frmManageTaxTypeGrid":
                       objForm = new frmManageTaxTypeGrid();
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageTaxTypeDetail), _Parent, ref objForm);
                       
                       break;
                    case "frmManageBonusTypeGrid":
                       objForm = new frmManageBonusTypeGrid();
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBonusDetail), _Parent, ref objForm);
                      
                       break;
                    case "frmManageAllowanceTypeGrid":
                       objForm = new frmManageAllowanceTypeGrid();
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAllowanceDetail), _Parent, ref objForm);
                       
                       break;
                    case "frmManageDeductionTypeGrid":
                       objForm = new frmManageDeductionTypeGrid();
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageDeductionDetail), _Parent, ref objForm);
                      
                       break;
                    case "frmManageAppraisalTypeGrid":
                       objForm = new frmManageAppraisalTypeGrid();
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAppraisalTypeDetail), _Parent, ref objForm);
                     
                       break;
                    case "frmManageUserGrid":
                       objForm = new frmManageUserGrid();
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageUserDetail), _Parent, ref objForm);
                      
                       break;
                    case "frmManageUserGroupGrid":
                       objForm = new frmManageUserGroupGrid();
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageUserGroupDetail), _Parent, ref objForm);
                     
                       break;
                    case "frmManagePaymentTypeGrid":
                       objForm = new frmManagePaymentTypeGrid();
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManagePaymentTypeDetail), _Parent, ref objForm);
                       
                       break;
                    case "frmManageFeesTypeGrid":
                       objForm = new frmManageFeesTypeGrid();
                       EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesTypeDetail), _Parent, ref objForm);
                       
                       break;
                    case "frmManageJobTypeGrid":
                       objForm = new frmManageFeesTypeGrid();
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageJobTypeDetail), _Parent, ref objForm);
                     
                       break;
                    case "frmManageJobTitleGrid":
                       objForm = new frmManageJobTitleGrid();
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageJobTitleDetail), _Parent, ref objForm);
                     
                       break;
                    case "frmManageBuildingsGrid":
                       objForm = new frmManageBuildingsGrid();
                       EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageBuildingDetail), _Parent, ref objForm);
                       break;
                    case "frmManageFloorGrid":
                       objForm = new frmManageFloorGrid();
                       EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFloorDetail), _Parent, ref objForm);
                       break;
                    case "frmManageRoomGrid":
                       objForm = new frmManageRoomGrid();
                       EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageRoomDetail), _Parent, ref objForm);
                       break;
                    case "frmManageSessionGrid":
                       objForm = new frmManageSessionGrid();
                       EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                      EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSessionDetail), _Parent, ref objForm);
                       break;
                    case "FrmManageFeesScheduleGrid":
                       objForm = new FrmManageFeesScheduleGrid();
                       EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageFeesScheduleDetail), _Parent, ref objForm);
                       break;
                    case "frmManageSubjectGrid":
                       objForm = new frmManageSubjectGrid();
                       EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
                       EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageSubject), _Parent, ref objForm);
                       break;
                }
            }      

        }

      

        private void grdMain_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
           


            if (_FormName == "frmManageFeesGrid")
            {
                if (e.ColumnIndex == 11  && !Convert.ToBoolean(grdMain[11, e.RowIndex].Value))
                {
                    IList objList = new ArrayList();
                    DomainContext objContext1 = new DomainContext(new ManageFees());
                    objContext1.AddField(EntityMapper.FeesManagement.FEESMANAGEMENTID, grdMain[0, e.RowIndex].Value);
                    objList = objContext1.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENT_BY_ID1);
                    DomainContext objContext = new DomainContext(new ManageFees());

                    objContext.AddField(EntityMapper.FeesManagement.FEESMANAGEMENTID, grdMain[0, e.RowIndex].Value);
                    objContext.AddField(EntityMapper.FeesManagement.Verify, true);
                    objContext.AddField(EntityMapper.FeesManagement.SCHOOLID, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().SchoolId);
                    objContext.AddField(EntityMapper.FeesManagement.BRANCHID, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().BranchId);
                    objContext.AddField(EntityMapper.FeesManagement.PAYMENTTYPEID, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().PaymentTypeId);
                    objContext.AddField(EntityMapper.FeesManagement.STUDENTID, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().StudentId);
                    objContext.AddField(EntityMapper.FeesManagement.GENERALREGISTRATIONNO, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().GeneralRegistrationNo);
                    objContext.AddField(EntityMapper.FeesManagement.DEPOSITERNAME, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().DepositerName);
                    objContext.AddField(EntityMapper.FeesManagement.DEPOSITERCNIC, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().DepositerCNIC);
                    objContext.AddField(EntityMapper.FeesManagement.PAYMENTDATE, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().PaymentDate);
                    objContext.AddField(EntityMapper.FeesManagement.PAYMENTTYPENO, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().PaymentTypeNo);
                    objContext.AddField(EntityMapper.FeesManagement.BANKBRANCH, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().BankBranch);
                    objContext.AddField(EntityMapper.FeesManagement.NETAMOUNT, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().NetAmount);
                    objContext.AddField(EntityMapper.FeesManagement.RECIEPTNO, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().RecieptNo);
                    objContext.AddField(EntityMapper.FeesManagement.FEESFORMONTH, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().FeesForMonth);
                    objContext.AddField(EntityMapper.FeesManagement.FEESFORYEAR, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().FeesForYear);
                    objContext.AddField(EntityMapper.FeesManagement.DESCRIPTION, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().Description);
                    objContext.AddField(EntityMapper.FeesManagement.RECIEPTBALANCE, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().RecieptBalance);
                    objContext.AddField(EntityMapper.FeesManagement.ACTIVE, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().Active);
                    objContext.AddField(EntityMapper.FeesManagement.CREATEDBY, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().CreatedBy);
                    objContext.AddField(EntityMapper.FeesManagement.CREATEDON, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().CreatedOn);
                    objContext.AddField(EntityMapper.FeesManagement.MODIFIEDBY, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().ModifiedBy);
                    objContext.AddField(EntityMapper.FeesManagement.MODIFIEDON, objContext1.BusinessObject.DataList[0].ConvertFeesManagement().ModifiedOn);
                    objContext.AddRecord(EntityMapper.Entities.FEESMANAGEMENT);
                    objContext.Submit();
                    objContext.Update(UseTransaction.YES);
                }
             
            }
        }

        private void frmTemplateGrid_Load(object sender, EventArgs e)
        {

        }

        private void grdMain_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            EdoftExpress.GlobalVariabel.SelectedRowId = Convert.ToInt32(grdMain[0, e.RowIndex].Value);
         
            
            
            //EdoftExpress.Utility.GUIUtility.FieldName = grdMain[1, e.RowIndex].Value.ToString();
        }

        private void grdMain_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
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
