using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DataLayer;
using DomainLayer;
using Utility;
using System.Collections;
using System.Configuration;
using System.Linq;
using System.Xml.Linq;



namespace EdoftExpress
{
    public partial class frmManageFeesDetail : EdoftExpress.frmTemplateDetail
    {
        bool AllowLoad = false;
        int SaveAndClose = 0; //By pass the SaveDialogBox
        int SaveCloseFlag = 0; //If requried field is empty then this flag remain 0 
        bool Saved = false; //By pass the SaveDialogBox if Latest entry is already saved
        bool valid = false;
        bool Edit = false;
        int StudentId;
        int SchoolId;
        int BranchId;
        int ClassId;
        int PaymentTypeId;
        int FeesAccountId;
        int iNetAmount = 0;
        int iBalance = 0;
        decimal iNetBalance = 0;
        decimal Balance = 0;
        int SelectedRow;
        public frmManageFeesDetail()
        {
            InitializeComponent();
        }

        private void frmManageFeesDetail_Load(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageFees());


            MainWindow objForm1 = (MainWindow)Application.OpenForms["MainWindow"];
            objForm1.spltPanelUpper.Panel1Collapsed = true;


            btnMainBar.Text = "Fees "; //Set the Main Heading to "Fees"

            if (this.ParentForm != null)
            {
                this.WindowState = FormWindowState.Maximized; //Set this window as maximize if it is not open as showdialog()
            }

            if (EdoftExpress.GlobalVariabel.SelectedRowId != 0)
            {
                foreach (Control ctrl in tbpFees.Controls)
                {
                    TextBox txtTemp = ctrl as TextBox;
                    ComboBox cmbTemp = ctrl as ComboBox;
                    Button btnTemp = ctrl as Button;
                    if (txtTemp != null)
                    {
                        txtTemp.ReadOnly = true;
                    }

                    else if (btnTemp != null)
                    {
                        btnTemp.Enabled = false;
                    }

                }
                dtpkPaymentDate.Enabled = false;
                cmbPaymentType.Enabled = false;
                cmbFeesType.Enabled = false;
                txtAmount.Enabled = false;
                tlbFees.Enabled = false;
                try
                {
                    objContext.AddField(EntityMapper.FeesManagement.FEESMANAGEMENTID, EdoftExpress.GlobalVariabel.SelectedRowId);
                    objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENT_BY_ID);

                    txtId.Text = objContext.BusinessObject.DataList[0].ConvertFeesManagement().FeesManagementId.ToString();
                    txtRecieptNo.Text = objContext.BusinessObject.DataList[0].ConvertFeesManagement().RecieptNo.ConvertString();
                    txtDescription.Text = objContext.BusinessObject.DataList[0].ConvertFeesManagement().Description;
                    txtGRNo.Text = objContext.BusinessObject.DataList[0].ConvertFeesManagement().GeneralRegistrationNo.ConvertString();
                    txtDepositerName.Text = objContext.BusinessObject.DataList[0].ConvertFeesManagement().DepositerName;
                    txtDepositerCNIC.Text = objContext.BusinessObject.DataList[0].ConvertFeesManagement().DepositerCNIC;
                    txtCustomData.Text = objContext.BusinessObject.DataList[0].ConvertFeesManagement().PaymentTypeNo.ToString();
                    txtCustomData.Visible = true;
                    lblCustomData.Visible = true;
                    //    if (objContext.BusinessObject.DataList[0].ConvertFeesManagement().FeesForMonth.ToString() != "NULL")
                    {
                        lblMonth.Text = objContext.BusinessObject.DataList[0].ConvertFeesManagement().FeesForMonth.ToString();
                        lblMonth.Enabled = false;
                        cmbMonth.Enabled = false;
                    }
                    //  if (objContext.BusinessObject.DataList[0].ConvertFeesManagement().FeesForYear.ConvertInteger()>0)
                    {
                        numericUpDownYear.Value = objContext.BusinessObject.DataList[0].ConvertFeesManagement().FeesForYear.ConvertInteger();
                        numericUpDownYear.Enabled = false;
                    }

                    //Load data by School Id
                    StudentId = objContext.BusinessObject.DataList[0].ConvertFeesManagement().StudentId.ConvertInteger();
                    SchoolId = objContext.BusinessObject.DataList[0].ConvertFeesManagement().SchoolId.ConvertInteger();
                    BranchId = objContext.BusinessObject.DataList[0].ConvertFeesManagement().BranchId.ConvertInteger();

                    PaymentTypeId = objContext.BusinessObject.DataList[0].ConvertFeesManagement().PaymentTypeId.ConvertInteger();



                    objContext.AddField(EntityMapper.School.SCHOOLID, SchoolId);
                    objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOL_BY_ID);
                    txtInstitute.Text = objContext.BusinessObject.DataList[0].ConvertSchool().Name;

                    objContext.AddField(EntityMapper.Branch.BRANCHID, BranchId);
                    objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_ID);
                    txtBranch.Text = objContext.BusinessObject.DataList[0].ConvertBranch().BranchName;

                    objContext.AddField(EntityMapper.PaymentType.PAYMENTTYPEID, PaymentTypeId);
                    cmbPaymentType.DataSource = objContext.Load(EntityMapper.Entities.PAYMENTTYPE, DomainMapper.GET_PAYMENTTYPE_BY_ID);
                    cmbPaymentType.DisplayMember = EntityMapper.PaymentType.DESCRIPTION;
                    cmbPaymentType.ValueMember = EntityMapper.PaymentType.PAYMENTTYPEID;

                    objContext.AddField(EntityMapper.StudentProfile.STUDENTID, StudentId);
                    objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_ID);
                    txtRollNo.Text = objContext.BusinessObject.DataList[0].ConvertStudentProfile().RollNo.ConvertString();
                    ClassId = objContext.BusinessObject.DataList[0].ConvertStudentProfile().Section.ClassesId.ConvertInteger();

                    objContext.AddField(EntityMapper.FeesType.CLASSId, ClassId);
                    cmbFeesType.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID);
                    cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
                    cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID;

                   




                    grdFeesManagementDetail.BringToFront();

                    objContext.AddField(EntityMapper.FeesManagementDetail.FEESMANAGEMENTID, txtId.Text);
                    grdFeesManagementDetail.DataSource = objContext.Load(EntityMapper.Entities.FEESMANAGEMENTDETAIL, DomainMapper.GET_FEESMANAGEMENTDETAIL_BY_ID);
                    for (int i = 0; i < grdFeesManagementDetail.Columns.Count; i++)
                    {

                        grdFeesManagementDetail.Columns[i].Width = 795 / 5;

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
            else
            {




                cmbMonth.SelectedIndex = (DateTime.Today.Month - 1);
                numericUpDownYear.Maximum = DateTime.Today.Year;
                numericUpDownYear.Value = DateTime.Today.Year;
                txtCustomData.Visible = false;
                lblCustomData.Visible = false;

                SchoolId = EdoftExpress.Utility.GUIUtility.intInstituteSelectedValue;
                BranchId = EdoftExpress.Utility.GUIUtility.intBranchSelectedValue;
                StudentId = EdoftExpress.Utility.GUIUtility.intStudentId;
                ClassId = EdoftExpress.Utility.GUIUtility.intClassSelectedValue;

                objContext.AddField(EntityMapper.FeesManagement.BRANCHID, BranchId);
                //objContext.Load(EntityMapper.Entities.FEESMANAGEMENT, DomainMapper.GET_FEESMANAGEMENTS_RNO);
                DALDataContext objDataContext = new DALDataContext();
                var RNo = (from oD in objDataContext.FeesManagements
                           where oD.BranchId == BranchId
                           select oD.RecieptNo).Max();
                txtRecieptNo.Text = (1 + RNo.ConvertInteger()).ToString();

                objContext.AddField(EntityMapper.School.SCHOOLID, SchoolId);
                objContext.Load(EntityMapper.Entities.SCHOOL, DomainMapper.GET_SCHOOL_BY_ID);

                txtInstitute.Text = objContext.BusinessObject.DataList[0].ConvertSchool().Name;

                objContext.AddField(EntityMapper.Branch.BRANCHID, BranchId);
                objContext.Load(EntityMapper.Entities.BRANCH, DomainMapper.GET_BRANCH_BY_ID);
                txtBranch.Text = objContext.BusinessObject.DataList[0].ConvertBranch().BranchName;

                objContext.AddField(EntityMapper.StudentProfile.STUDENTID, StudentId);
                objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_ID);
                txtGRNo.Text = objContext.BusinessObject.DataList[0].ConvertStudentProfile().GeneralRegistrationNo.ConvertString();
                txtRollNo.Text = objContext.BusinessObject.DataList[0].ConvertStudentProfile().RollNo.ConvertString();
                txtNetBalance.Text = objContext.BusinessObject.DataList[0].ConvertStudentProfile().Balance.ToString();
                Balance = objContext.BusinessObject.DataList[0].ConvertStudentProfile().Balance.ConvertDecimal();
                lblBlancetxt.Text = objContext.BusinessObject.DataList[0].ConvertStudentProfile().Balance.ToString();
                BindCombo();
                if (cmbFeesType.Items.Count > 0)
                {
                    cmbFeesType.SelectedIndex = 0;
                }
            }
            Saved = false;
            AllowLoad = true;




        }








        private void btnPaymentType_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageFees());
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
            Form objForm = new frmManagePaymentTypeDetail();
            objForm.ShowDialog();


            if (EdoftExpress.Utility.GUIUtility.intPaymentTypeSelectedValue != 0)

            { BindCombo(); }
        }

        private void btnAddFeesType_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageFees());
            EdoftExpress.GlobalVariabel.SelectedRowId = 0;
            Form objForm = new frmManageFeesTypeDetail();
            objForm.ShowDialog();


            if (EdoftExpress.Utility.GUIUtility.intFeesTypeSelectedValue != 0)

            { BindCombo(); }
        }



        private void cmbPaymentType_SelectedValueChanged(object sender, EventArgs e)
        {
            if (AllowLoad)
            {
                DomainContext objContext = new DomainContext(new ManageFees());

                objContext.AddField(EntityMapper.PaymentType.PAYMENTTYPEID, cmbPaymentType.SelectedValue);
                objContext.Load(EntityMapper.Entities.PAYMENTTYPE, DomainMapper.GET_PAYMENTTYPE_BY_ID);

                if (objContext.BusinessObject.DataList[0].ConvertPaymentType().AddCustomData == true)
                {
                    txtAddCustomData.Visible = true;

                }
                else
                {
                    txtAddCustomData.Visible = false;
                }
            }
        }

        private void txtAddCustomData_Leave(object sender, EventArgs e)
        {
            txtAddCustomData.Visible = false;
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageFees());
            DomainContext objContext1 = new DomainContext(new ManageStudent());
            try
            {
                if (txtId.Text == "-1" || txtId.Text == "" || txtId.Text.Length <= 0) //insert new record
                {
                    if (!valid) { errpFees.SetError(txtAmount, "Please Enter Amount."); txtAmount.BackColor = Color.AliceBlue; return; }
                    if (cmbPaymentType.SelectedValue == null) { MessageBox.Show("Please Select Payment Type."); return; }
                    objContext.AddField(EntityMapper.FeesManagement.SCHOOLID, SchoolId);
                    objContext.AddField(EntityMapper.FeesManagement.BRANCHID, BranchId);
                    objContext.AddField(EntityMapper.FeesManagement.DESCRIPTION, txtDescription.Text);
                    objContext.AddField(EntityMapper.FeesManagement.RECIEPTNO, txtRecieptNo.Text);
                    objContext.AddField(EntityMapper.FeesManagement.PAYMENTTYPEID, cmbPaymentType.SelectedValue);
                    objContext.AddField(EntityMapper.FeesManagement.STUDENTID, StudentId);
                    objContext.AddField(EntityMapper.FeesManagement.DEPOSITERNAME, txtDepositerName.Text);
                    objContext.AddField(EntityMapper.FeesManagement.DEPOSITERCNIC, txtDepositerCNIC.Text);
                    objContext.AddField(EntityMapper.FeesManagement.PAYMENTTYPENO, txtAddCustomData.Text);
                    objContext.AddField(EntityMapper.FeesManagement.MODIFIEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesManagement.CREATEDON, DateTime.Today);
                    objContext.AddField(EntityMapper.FeesManagement.CREATEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesManagement.MODIFIEDBY, "Anonymous");
                    objContext.AddField(EntityMapper.FeesManagement.ACTIVE, true);
                    objContext.AddField(EntityMapper.FeesManagement.PAYMENTDATE, dtpkPaymentDate.Value);
                    objContext.AddField(EntityMapper.FeesManagement.NETAMOUNT, txtNetAmount.Text);
                    objContext.AddField(EntityMapper.FeesManagement.GENERALREGISTRATIONNO, txtGRNo.Text);
                    objContext.AddField(EntityMapper.FeesManagement.FEESFORMONTH, cmbMonth.SelectedItem);
                    objContext.AddField(EntityMapper.FeesManagement.FEESFORYEAR, numericUpDownYear.Value);
                    objContext.AddRecord(EntityMapper.Entities.FEESMANAGEMENT);


                    for (int count = 0; count < grdFeesManagement.RowCount - 1; count++)
                    {

                        objContext.AddField(EntityMapper.FeesManagementDetail.ACTUALAMOUNT, grdFeesManagement[3, count].Value);
                        objContext.AddField(EntityMapper.FeesManagementDetail.PAYABLEAMOUNT, grdFeesManagement[4, count].Value);
                        objContext.AddField(EntityMapper.FeesManagementDetail.PAIDAMOUNT, grdFeesManagement[5, count].Value);
                        objContext.AddField(EntityMapper.FeesManagementDetail.BALANCE, grdFeesManagement[6, count].Value);
                        objContext.AddField(EntityMapper.FeesManagementDetail.COMMENTS, grdFeesManagement[8, count].Value);
                        objContext.AddField(EntityMapper.FeesManagementDetail.STATUS, grdFeesManagement[7, count].Value);
                        objContext.AddField(EntityMapper.FeesManagementDetail.FEESTYPEID, grdFeesManagement[9, count].Value);
                        objContext.AddField(EntityMapper.FeesManagementDetail.MODIFIEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.FeesManagementDetail.CREATEDON, DateTime.Today);
                        objContext.AddField(EntityMapper.FeesManagementDetail.CREATEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.FeesManagementDetail.MODIFIEDBY, "Anonymous");
                        objContext.AddField(EntityMapper.FeesManagementDetail.ACTIVE, true);


                        objContext.AddRecord(EntityMapper.Entities.FEESMANAGEMENTDETAIL);
                        objContext.Append();


                    }
                    objContext.Submit();
                    objContext.Insert(UseTransaction.YES);
                    txtId.Text = objContext.BusinessObject.ConvertManageFees().ID.ToString();

                    objContext.BusinessObject.ConvertManageFees().EntityObject.ConvertFeesManagement().StudentProfile.Balance = txtNetBalance.Text.ConvertDecimal();
                    objContext.UpdateCurrentContext(UseTransaction.NO);

                    Saved = true; //To bypass the SaveDialogBox


                    MessageBox.Show("New record  created successfully....", "Edoft");

                    this.Close();
                }



                SaveCloseFlag = 1;//To bypass the SaveDialogBox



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
            if (valid)
            {

                Form objFrm = new frmPopUpSearch();
                objFrm.ShowDialog();
            }
            else
            {
                errpFees.SetError(txtAmount, "Please Enter Amount");
                txtAmount.BackColor = Color.AliceBlue;
            }
        }




        private void btnClose_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        public void BindCombo()
        {
            {
                decimal dActual;
                decimal dDiscount;

                DomainContext objContext = new DomainContext(new ManageFees());
                try
                {
                    objContext.AddField(EntityMapper.FeesType.CLASSId, ClassId);
                    cmbFeesType.DataSource = objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_CLASS_ID);
                    cmbFeesType.DisplayMember = EntityMapper.FeesType.DESCRIPTION;
                    cmbFeesType.ValueMember = EntityMapper.FeesType.FEESTYPEID;

                
                    if (cmbFeesType.Text == "Balance Clearance")
                    {
                        txtActualAmount.Text = txtNetBalance.Text;
                    }
                    else
                    {
                        if (cmbFeesType.Items.Count > 0)
                        { txtActualAmount.Text = objContext.BusinessObject.DataList[0].ConvertFeesType().Amount.ToString(); }
                        else
                        {
                            MessageBox.Show("Before this, please add the Fees Type and its amount. ");
                            return;
                           
                        }
                        

                    }
                    
                     dActual = txtActualAmount.Text.ConvertDecimal(); 

                    objContext.AddField(EntityMapper.FeesAccount.STUDENTID, StudentId);
                    cmbDiscount.DataSource = objContext.Load(EntityMapper.Entities.FEESACCOUNT, DomainMapper.GET_FEESACCOUNT_BY_STUDENTID);
                    cmbDiscount.DisplayMember = EntityMapper.FeesAccount.DISCOUNT;
                    cmbDiscount.ValueMember = EntityMapper.FeesAccount.FEESTYPEID;
                    cmbDiscount.SelectedValue = cmbFeesType.SelectedValue;


                    if (cmbDiscount.SelectedValue != null)
                    { dDiscount = objContext.BusinessObject.DataList[0].ConvertFeesAccount().Discount.ConvertDecimal(); }
                    else
                    { dDiscount = 0; }

                    txtPayableAmount.Text = "" + (dActual - dDiscount);
                    cmbPaymentType.DataSource = objContext.Load(EntityMapper.Entities.PAYMENTTYPE, DomainMapper.GET_PAYMENTTYPES);
                    cmbPaymentType.DisplayMember = EntityMapper.PaymentType.DESCRIPTION;
                    cmbPaymentType.ValueMember = EntityMapper.PaymentType.PAYMENTTYPEID;
                    if (cmbPaymentType.Items.Count == 0)
                    {
                        MessageBox.Show("Before this,please add payment type.");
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


        private void btnAdd_Click(object sender, EventArgs e)
        {
            iNetAmount = 0;
            iNetBalance = 0;
            string strStatus = string.Empty;

            //  iNetBalance = txtNetBalance.Text.ConvertDecimal();
            if (txtBalance.Text.ConvertDecimal() == 0)
            {
                strStatus = "Full Paid";
            }
            else if (txtBalance.Text.ConvertDecimal() > 0)
            {
                strStatus = "Partial Paid";
            }
            if (valid == true)
            {
                Regex regex = new Regex("^[0-9]+$");
                if (regex.IsMatch(txtAmount.Text))
                {
                    //Balance += txtBalance.Text.ConvertDecimal();

                    valid = true;
                    if (!Edit)
                    {


                        grdFeesManagement.Rows.Add("Edit", "Delete", cmbFeesType.Text, txtActualAmount.Text, txtPayableAmount.Text, txtAmount.Text, txtBalance.Text, strStatus, txtComments.Text, cmbFeesType.SelectedValue);


                    }
                    else if (Edit)
                    {
                        for (int iCount = 0; iCount < grdFeesManagement.RowCount - 1; iCount++)
                            if (grdFeesManagement[2, iCount].Value.ToString() == "Balance Clearance")
                            {

                                Balance = 0;

                                break;
                            }
                            else
                            {

                                Balance = lblBlancetxt.Text.ConvertDecimal();
                            }
                        if (txtBalance.Text.ConvertDecimal() == 0)
                        {
                            strStatus = "Full Paid";
                        }
                        else if (txtBalance.Text.ConvertDecimal() > 0)
                        {
                            strStatus = "Partial Paid";
                        }
                        grdFeesManagement.Rows[SelectedRow].SetValues("Edit", "Delete", cmbFeesType.Text, txtActualAmount.Text, txtPayableAmount.Text, txtAmount.Text, txtBalance.Text, strStatus, txtComments.Text, cmbFeesType.SelectedValue);
                        for (int iCount = 0; iCount < grdFeesManagement.RowCount - 1; iCount++)
                        {

                            Balance += grdFeesManagement[6, iCount].Value.ConvertDecimal();

                        }



                        btnAdd.Text = "Add";

                    }
                    errpFees.SetError(txtAmount, "");
                    txtAmount.BackColor = Color.White;
                    for (int iCount = 0; iCount < grdFeesManagement.RowCount; iCount++)
                    {
                        iNetAmount += grdFeesManagement[5, iCount].Value.ConvertInteger();

                    }

                    if (!Edit)
                    {
                        if (cmbFeesType.Text == "Balance Clearance")
                        {
                            Balance = txtBalance.Text.ConvertDecimal();
                        }
                        else
                        {
                            Balance += txtBalance.Text.ConvertDecimal();
                        }
                    }
                    iNetBalance = Balance;


                    txtAmount.Text = "";
                    txtBalance.Text = "0";
                    txtComments.Text = "";


                }
                else
                {
                    errpFees.SetError(txtAmount, "Please Enter Amount.");
                    txtAmount.BackColor = Color.AliceBlue;
                }
                txtNetAmount.Text = iNetAmount.ToString();
                txtNetBalance.Text = iNetBalance.ToString();
                txtAmount.Text = "0";
                txtBalance.Text = "0";
                cmbFeesType_SelectedValueChanged(sender, e);
            }
        }
        private void cmbFeesType_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }


        private void txtAmount_Enter(object sender, EventArgs e)
        {

        }

        private void txtAmount_KeyPress_1(object sender, KeyPressEventArgs e)
        {


            if (e.KeyChar == 13)
            {

                btnAdd_Click(sender, e);


            }

        }

        private void txtAmount_Validating(object sender, CancelEventArgs e)
        {
            Regex regex = new Regex("^[0-9]+$");

            if (!regex.IsMatch(txtAmount.Text))
            {
                errpFees.SetError(txtAmount, "Please Enter Amount in Number");
                txtAmount.BackColor = Color.AliceBlue;
            }
            else
            {
                if (txtAmount.Text.ConvertDecimal() > txtPayableAmount.Text.ConvertDecimal())
                {
                    errpFees.SetError(txtAmount, "Please Enter Amount equal or less then Payable Amount.");
                    txtAmount.BackColor = Color.AliceBlue;
                    valid = false;
                }
                else
                {
                    errpFees.SetError(txtAmount, "");
                    txtAmount.BackColor = Color.White;
                }
            }
        }

        private void frmManageFeesDetail_FormClosing(object sender, FormClosingEventArgs e)
        {
            //MainWindow objForm = (MainWindow)Application.OpenForms["MainWindow"];

            DialogResult result = new DialogResult();

            if (!Saved)
            {
                if (valid)
                {
                    result = MessageBox.Show("Do you want to save?", "Edoft", MessageBoxButtons.YesNoCancel);

                    if (result == DialogResult.Yes)
                    {
                        btnSave_Click_1(sender, e);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        e.Cancel = true;
                    }
                }
                else
                {
                    result = MessageBox.Show("Do you want to close?", "Edoft", MessageBoxButtons.YesNo);
                    if (result == DialogResult.No)
                    {
                        e.Cancel = true;
                    }

                }

            }
        }

        private void grdFeesManagement_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                SelectedRow = e.RowIndex;
                Edit = true;
                btnAdd.Text = "Edit";
                cmbFeesType.Text = grdFeesManagement[2, e.RowIndex].Value.ToString();
                txtAmount.Text = grdFeesManagement[5, e.RowIndex].Value.ToString();
                txtBalance.Text = grdFeesManagement[6, e.RowIndex].Value.ToString();
                txtComments.Text = grdFeesManagement[8, e.RowIndex].Value.ToString();
                cmbFeesType.Focus();

            }
            else if (e.ColumnIndex == 1)
            {
                if (MessageBox.Show("Do you want to delete?", "Edoft", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    iNetAmount = 0;
                    grdFeesManagement.Rows.RemoveAt(e.RowIndex);
                    for (int iCount = 0; iCount < grdFeesManagement.RowCount; iCount++)
                    {
                        iNetAmount += grdFeesManagement[3, iCount].Value.ConvertInteger();

                    }
                    txtNetAmount.Text = iNetAmount.ToString();

                }


            }
        }

        private void cmbFeesType_SelectedValueChanged(object sender, EventArgs e)
        {
            decimal dActual = 0;
            decimal dDiscount = 0;



            if (AllowLoad)
            {
                DomainContext objContext = new DomainContext(new ManageFees());
                try
                {
                    objContext.AddField(EntityMapper.FeesType.FEESTYPEID, cmbFeesType.SelectedValue);
                    objContext.Load(EntityMapper.Entities.FEESTYPE, DomainMapper.GET_FEESTYPE_BY_ID);
                    if (cmbFeesType.Text == "Balance Clearance")
                    {
                        txtActualAmount.Text = txtNetBalance.Text;
                    }
                    else
                    {
                        txtActualAmount.Text = objContext.BusinessObject.DataList[0].ConvertFeesType().Amount.ToString();
                    }
                    dActual = txtActualAmount.Text.ConvertDecimal();



                    objContext.AddField(EntityMapper.FeesAccount.STUDENTID, StudentId);
                    cmbDiscount.DataSource = objContext.Load(EntityMapper.Entities.FEESACCOUNT, DomainMapper.GET_FEESACCOUNT_BY_STUDENTID);
                    cmbDiscount.DisplayMember = EntityMapper.FeesAccount.DISCOUNT;
                    cmbDiscount.ValueMember = EntityMapper.FeesAccount.FEESTYPEID;
                    cmbDiscount.SelectedValue = cmbFeesType.SelectedValue;

                    if (cmbDiscount.Text == "")
                    {
                        cmbDiscount.Text = "0";
                    }
                    else
                    {
                        dDiscount = cmbDiscount.Text.ConvertDecimal();
                    }
                    // dDiscount = cmbDiscount.SelectedItem.ConvertFloat();
                    txtPayableAmount.Text = "" + (dActual - dDiscount);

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
            for (int iCount = 0; iCount < grdFeesManagement.RowCount - 1; iCount++)
            {
                if ((grdFeesManagement[2, iCount].Value.ToString() == cmbFeesType.Text))
                {
                    if (cmbFeesType.Text != "Balance Clearance")
                    {
                        grdFeesManagement.Rows[iCount].Selected = true;
                        Edit = true;
                        btnAdd.Text = "EDIT";
                        cmbFeesType.Text = grdFeesManagement[2, iCount].Value.ToString();
                        txtAmount.Text = grdFeesManagement[5, iCount].Value.ToString();
                        txtBalance.Text = grdFeesManagement[6, iCount].Value.ToString();
                        txtComments.Text = grdFeesManagement[8, iCount].Value.ToString();
                        txtAmount.Focus();
                        SelectedRow = iCount;
                        break;
                    }
                    else
                    {
                        btnAdd.Enabled = false;
                        txtAmount.Enabled = false;
                        txtComments.Enabled = false;

                    }



                }
                else
                {
                    Edit = false;
                    txtAmount.Text = "";
                    txtBalance.Text = "0";
                    txtComments.Text = "";
                    btnAdd.Text = "Add";
                }

            }
        }

        private void txtAmount_Leave(object sender, EventArgs e)
        {
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            Decimal dPayable = 0;
            Decimal dPaid = 0;
            Regex regex = new Regex("^[0-9]+$");
            if (regex.IsMatch(txtAmount.Text))
            {
                if (txtAmount.Text.ConvertDecimal() > txtPayableAmount.Text.ConvertDecimal())
                {
                    errpFees.SetError(txtAmount, "Please Enter Amount equal or less then Payable Amount.");
                    txtAmount.BackColor = Color.AliceBlue;
                    valid = false;
                }
                else
                {
                    dPayable = txtPayableAmount.Text.ConvertDecimal();
                    dPaid = txtAmount.Text.ConvertDecimal();
                    txtBalance.Text = (dPayable - dPaid).ToString();
                    txtAmount.BackColor = Color.White;
                    errpFees.SetError(txtAmount, "");
                    valid = true;
                }
            }
            else
            {
                txtBalance.Text = "!!!";
            }
        }

        private void cmbFeesType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //    if (cmbFeesType.Text == "Balance Clearance")
            //   {
            //       txtActualAmount.Text = txtNetBalance.Text;
            //    }
        }

        private void txtActualAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtActualAmount.Text == "0.00")
            {
                btnAdd.Enabled = false;
                txtAmount.Enabled = false;
            }
            else
            {
                btnAdd.Enabled = true;
                txtAmount.Enabled = true;

            }
        }

        private void txtNetBalance_TextChanged(object sender, EventArgs e)
        {

        }


    }
}
