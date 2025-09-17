using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EdoftExpress
{
    public partial class frmStudentDashBoard : EdoftExpress.frmTemplateDetail
    {
        protected Form _Parent;
        protected string _FormName;
        Form objForm;
        MainWindow objfrm = (MainWindow)Application.OpenForms["MainWindow"];
        public frmStudentDashBoard()
        {
            InitializeComponent();
        }

        private void frmStudentDashBoard_Load(object sender, EventArgs e)
        {
            objfrm.spltPanelUpper.Panel1Collapsed = true;      
            objfrm.lblUpHeading.Text = "Student";
            objfrm.penSubtask.Visible = true;
            objfrm.penSubtaskStudent.BringToFront();
            objfrm.cmbFind.Items.Clear();
           // tlbDetail.Hide();
            btnMainBar.Text = "Student";
            this.WindowState = FormWindowState.Maximized;
            _Parent = this.MdiParent;
            objForm = new frmStudentDashBoard();
            _FormName = this.Name;
            EdoftExpress.Utility.GUIUtility.Box = 0;
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
         
        }
              

        private void btn_Click(object sender, EventArgs e)
        {

          
            Button btnTemp = (Button)sender;

                    foreach (Control ctrButton in Controls)
                    {

                        ctrButton.Tag = "0";
                      
                    }
               
            
            btnTemp.Tag = "1";
       
            switch (btnTemp.Name)
            {
                case "btnDashStudent":
                    {
                       
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentGrid), _Parent, ref objForm);
                        break;
                    }
                case "btnDashAdmissionType":
                    {
                      
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageAdmissionTypeGrid), _Parent, ref objForm);
                        break;
                    }
                case "btnDashAttendance":
                    {
                        EdoftExpress.Utility.GUIUtility.tab = 6;
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), _Parent, ref objForm);
                        break;
                    }

                case "btnDashFeeSchedule":
                    {
                        EdoftExpress.Utility.GUIUtility.tab = 9;
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), _Parent, ref objForm);
                        break;
                    }
                case "btnDashFeesHistory":
                    {
                        EdoftExpress.Utility.GUIUtility.tab = 8;
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), _Parent, ref objForm);
                        break;
                    }
                case "btnDashStdAchievments":
                    {
                        EdoftExpress.Utility.GUIUtility.tab = 4;
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), _Parent, ref objForm);
                        break;
                    }
                case "btnDashStdEducation":
                    {
                        EdoftExpress.Utility.GUIUtility.tab = 2;
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), _Parent, ref objForm);
                        break;
                    }
                case "btnDashStdExtracurricular":
                    {
                        EdoftExpress.Utility.GUIUtility.tab = 3;
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), _Parent, ref objForm);
                        break;
                    }
                case "btnDashStdGeneral":
                    {
                        EdoftExpress.Utility.GUIUtility.tab = 0;
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), _Parent, ref objForm);
                        break;
                    }
                case "btnDashStdMedical":
                    {
                        EdoftExpress.Utility.GUIUtility.tab = 1;
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), _Parent, ref objForm);
                        break;
                    }
                case "btnDashStdRelatives":
                    {
                        EdoftExpress.Utility.GUIUtility.tab = 5;
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), _Parent, ref objForm);
                        break;
                    }
                case "btnDashFeesDiscount":
                    {
                        EdoftExpress.Utility.GUIUtility.tab = 7;
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmManageStudentDetail), _Parent, ref objForm);
                        break;
                    }

                case "btnStudentList":
                    {
                     
                        EdoftExpress.Utility.GUIUtility.ShowForm(typeof(frmStudentLists), _Parent, ref objForm);
                        break;
                    }

                default:
                    {
                        break;
                    }
            }

           


        }

     
        private void btn_MouseEnter(object sender, EventArgs e)
        {
            Button btnTemp = (Button)sender;
            if (btnTemp.Tag != "1")

            { btnTemp.BackgroundImage = global::EdoftExpress.Properties.Resources.orange; }

        }
        private void btn_MouseLeave(object sender, EventArgs e)
        {
            Button btnTemp = (Button)sender;
            if (btnTemp.Tag != "1")
            {
                btnTemp.BackgroundImage = global::EdoftExpress.Properties.Resources.lightblue ;
            }
        }
    }
}
