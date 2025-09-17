using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using Utility;

namespace EdoftExpress
{
    public partial class frmDashBoard : Form
    {
        Form _Parent;
        Form objForm;
        bool IsButtonClick = false;
        public frmDashBoard()
        {
            InitializeComponent();
        }

        private void frmDashBoard_Load(object sender, EventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelUpper.Panel1Collapsed = true;
            _Parent = this.MdiParent;
            objForm = new frmDashBoard();
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
           
            this.WindowState = FormWindowState.Maximized;
            BindCombo();
            btnDashFees_Click(sender, e);
            btnInstitute.Focus();

        }


        void BindCombo()
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                cmbSchool.DisplayMember = EntityMapper.School.NAME;
                cmbSchool.ValueMember = EntityMapper.School.SCHOOLID;
                cmbBranch.DisplayMember = EntityMapper.Branch.BRANCHNAME;
                cmbBranch.ValueMember = EntityMapper.Branch.BRANCHID;

                cmbSchool.DataSource = objContext.Load(EntityMapper.Entities.SCHOOL,DomainMapper.GET_SCHOOLS_SORT);

                objContext.AddField(EntityMapper.Branch.SCHOOLID,Convert.ToInt32(cmbSchool.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH,DomainMapper.GET_BRANCH_BY_SCHOOL_ID);


            }
            catch (Exception ex)
            {

            }
            finally
            {
                objContext = null;
            }
        
        
        }

        private void frmDashBoard_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            
        }





        private void btnInstitute_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmInstituteDashBoard), _Parent, ref objForm);

        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmUserDashBoard), _Parent, ref objForm);
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmEmployeeDashBoard), _Parent, ref objForm);
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmStudentDashBoard), _Parent, ref objForm);
        }

        private void btnResult_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmResultsDashBoard), _Parent, ref objForm);
        }

        private void btnFees_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmFeesDashBoard), _Parent, ref objForm);
        }

        private void btnTimetable_Click(object sender, EventArgs e)
        {
            //EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmTimetableDashBoard), _Parent, ref objForm);
           // EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmMainTimetable), _Parent, ref objForm);
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmPopUpSchool), _Parent, ref objForm);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageReports), _Parent, ref objForm);
        }


        private void btn1_MouseEnter(object sender, EventArgs e)
        {
            Button btnCurrent = (Button)sender;

            if (btnCurrent.Tag != "1")

            { btnCurrent.BackgroundImage = global::EdoftExpress.Properties.Resources.btn2; }

        }

        private void btn1_MouseLeave(object sender, EventArgs e)
        {
            Button btnCurrent = (Button)sender;

            if (btnCurrent.Tag != "1")
            {


                btnCurrent.BackgroundImage = global::EdoftExpress.Properties.Resources.bar3;


            }
            else
            {
                btnCurrent.BackgroundImage = global::EdoftExpress.Properties.Resources.btn1;
            }



        }
        private void btnDashFees_Click(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageFees());
            try
            {
                tbcStudent.Visible = false;
                foreach (Control ctrlButton in panDash.Controls)
                {
                    ctrlButton.Tag = "0";
                    ctrlButton.BackgroundImage = global::EdoftExpress.Properties.Resources.bar3;
                }
                btnDashFees.Tag = "1";
                btnDashFees.BackgroundImage = global::EdoftExpress.Properties.Resources.btn1;
                tbpcDashFees.Visible = true;
                cmbOutStanding.SelectedIndex = 0;
                objContext.AddField(EntityMapper.StudentProfile.SECTIONID,Convert.ToInt32(cmbBranch.SelectedValue));
                grdDashFees.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_BALANCE);
                grdDashFees.Columns[5].Visible = false;
                grdDashFees.Columns[3].Width = 170;
                //for (int iCount = 0; iCount < grdDashFees.Columns.Count - 1; iCount++)
                //{
                //    grdDashFees.Columns[iCount].Width = 819 / 7;
                //}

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

        private void btnDashStudent_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (Control ctrlButton in panDash.Controls)
                {
                    ctrlButton.Tag = "0";
                    ctrlButton.BackgroundImage = global::EdoftExpress.Properties.Resources.bar3;

                }
                btnDashStudent.Tag = "1";
                btnDashStudent.BackgroundImage = global::EdoftExpress.Properties.Resources.btn1;
                tbpcDashFees.Visible = false;
                tbcStudent.Visible = true;
                tbcStudent.BringToFront();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }




        }

        private void btnDashTeacher_Click(object sender, EventArgs e)
        {
            foreach (Control ctrlButton in panDash.Controls)
            {
                ctrlButton.Tag = "0";
                ctrlButton.BackgroundImage = global::EdoftExpress.Properties.Resources.bar3;

            }
            btnDashTeacher.Tag = "1";
            btnDashTeacher.BackgroundImage = global::EdoftExpress.Properties.Resources.btn1;
            tbpcDashFees.Visible = false;
        }

        private void btnDashEmployee_Click(object sender, EventArgs e)
        {
            foreach (Control ctrlButton in panDash.Controls)
            {
                ctrlButton.Tag = "0";
                ctrlButton.BackgroundImage = global::EdoftExpress.Properties.Resources.bar3;

            }
            btnDashEmployee.Tag = "1";
            btnDashEmployee.BackgroundImage = global::EdoftExpress.Properties.Resources.btn1;
            tbpcDashFees.Visible = false;
        }

        private void btnDashTimetable_Click(object sender, EventArgs e)
        {
            foreach (Control ctrlButton in panDash.Controls)
            {
                ctrlButton.Tag = "0";
                ctrlButton.BackgroundImage = global::EdoftExpress.Properties.Resources.bar3;

            }
            btnDashTimeTable.Tag = "1";
            btnDashTimeTable.BackgroundImage = global::EdoftExpress.Properties.Resources.btn1;
            tbpcDashFees.Visible = false;
        }

        private void btnDashReports_Click(object sender, EventArgs e)
        {
            foreach (Control ctrlButton in panDash.Controls)
            {
                ctrlButton.Tag = "0";
                ctrlButton.BackgroundImage = global::EdoftExpress.Properties.Resources.bar3;

            }
            btnDashReports.Tag = "1";
            btnDashReports.BackgroundImage = global::EdoftExpress.Properties.Resources.btn1;
            tbpcDashFees.Visible = false;
        }

        private void grdDashFees_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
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

        private void grdDashFees_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

          //  EdoftExpress.Utility.GUIUtility.ShowForm(typeof(FrmFeesChallanDetail), _Parent, ref objForm);


            frmPrintFeesClearance objForm = new frmPrintFeesClearance();
            GlobalVariabel.iStudentId = Convert.ToInt32(grdDashFees[5,e.RowIndex].Value);

            objForm.ShowDialog();
        }

        private void cmbSchool_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute() );
            try
            {
                objContext.AddField(EntityMapper.Branch.SCHOOLID,Convert.ToInt32(cmbSchool.SelectedValue));
                cmbBranch.DataSource = objContext.Load(EntityMapper.Entities.BRANCH,DomainMapper.GET_BRANCH_BY_SCHOOL_ID);
                 btnDashFees_Click(sender, e);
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
                btnDashFees_Click(sender, e);
            }
            catch (Exception ex)
            { 
            
            }
        }

        //private void tbpcDashFees_DrawItem(object sender, DrawItemEventArgs e)
        //{

        //    Font TabFont;
                   

        //    Brush gradientBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
        //              e.Bounds, Color.FromArgb(115,183,235), Color.White,
        //              System.Drawing.Drawing2D.LinearGradientMode.Vertical);
        //    e.Graphics.FillRectangle(gradientBrush, e.Bounds);
         
        //    Brush ForeBrush = new SolidBrush(Color.Black);//Set foreground color
        //    if (e.Index == this.tbpcDashFees.SelectedIndex)
        //    {
        //        TabFont = new Font(e.Font, FontStyle.Bold);
        //        //ForeBrush = Brushes.SandyBrown;
        //    }
        //    else
        //    {
        //        TabFont = e.Font;
        //    }
        //    string TabName = this.tbpcDashFees.TabPages[e.Index].Text;
        //    StringFormat sf = new StringFormat();
        //   sf.Alignment = StringAlignment.Center;
        //  //  e.Graphics.FillRectangle(gradientBrush, e.Bounds);
          
        //   Rectangle r = e.Bounds;
        //  r = new Rectangle(r.X, r.Y+1 , r.Width+10, r.Height);
        //    e.Graphics.DrawString(TabName, TabFont, ForeBrush,r, sf);
          
        //    sf.Dispose();
        //    if (e.Index == this.tbpcDashFees.SelectedIndex)
        //    {
        //        TabFont.Dispose();
        //        gradientBrush.Dispose();
        //    }
        //    else
        //    {
        //        gradientBrush.Dispose();
        //        ForeBrush.Dispose();
        //    }
        //}






    }
}
