using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Data.Linq;
using System.Windows.Forms;
using DomainLayer;
using Utility;
using DataLayer;

namespace EdoftExpress
{
    public partial class frmIssueLetter : EdoftExpress.frmTemplateDetail
    {
        public frmIssueLetter()
        {
            InitializeComponent();
        }

        List<temp> objList = new List<temp>();
        private void frmIssueLetter_Load(object sender, EventArgs e)
        {
            
            
            BindCombo();
            BindGrid();
        }
        private class temp {
          public  int id;
        }

        void BindCombo()
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
              
                cmbClass.DisplayMember = "ClassSection";
                cmbClass.ValueMember = EntityMapper.Section.SECTIONID;
                objContext.AddField(EntityMapper.StudentProfile.SECTIONID, Convert.ToInt32(Utility.GUIUtility.intBranchSelectedValue));
                cmbClass.DataSource = objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_BRANCHID);
               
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


        void BindGrid()
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            try
            {
                grdMain.Rows.Clear();
             


               
                    objContext.AddField(EntityMapper.StudentProfile.SECTIONID, Convert.ToInt32(cmbClass.SelectedValue));
                    objContext.Load(EntityMapper.Entities.STUDENTPROFILE, DomainMapper.GET_STUDENTPROFILE_BY_SECTION);


                    for (int iCount = 0; iCount < objContext.BusinessObject.DataList.Count; iCount++)
                    {
                        grdMain.Rows.Add(objContext.BusinessObject.DataList[iCount].ConvertStudentProfile().StudentId,
                                          "Checked",
                                         objContext.BusinessObject.DataList[iCount].ConvertStudentProfile().RollNo,
                                         objContext.BusinessObject.DataList[iCount].ConvertStudentProfile().FirstName + " " + objContext.BusinessObject.DataList[iCount].ConvertStudentProfile().LastName
                                         );

                    }

                
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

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

        private void cmbClass_SelectionChangeCommitted(object sender, EventArgs e)
        {
            BindGrid();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                temp t;
                for (int iRow = 0; iRow < grdMain.RowCount; iRow++)
                {
                    if (Convert.ToString(grdMain[1, iRow].Value)=="Checked")
                    {
                        t = new temp();
                        t.id = Convert.ToInt32(grdMain[0, iRow].Value);
                        var res = objList.Where(s => s.id == t.id).ToList();
                        if (res.Count == 0)
                        {

                            grdSelected.Rows.Add(CloneWithValues(grdMain.Rows[iRow]));
                            objList.Add(t);
                        }
                      
                    }
                }
                grdSelected.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public DataGridViewRow CloneWithValues(DataGridViewRow row)
        {
            DataGridViewRow clonedRow = (DataGridViewRow)row.Clone();
            for (Int32 index = 0; index < row.Cells.Count; index++)
            {
                if(index!=1)
                clonedRow.Cells[index].Value = row.Cells[index].Value;
            }
            return clonedRow;
        }

      
        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {

                foreach (DataGridViewRow row in grdSelected.SelectedRows)
                {

                    objList.Remove(objList.Where(s=>s.id == Convert.ToInt32(row.Cells[0].Value)).First());
                    grdSelected.Rows.RemoveAt(row.Index);
                   
                }
                grdSelected.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void grdSelected_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void grdSelected_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
         
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                frmPrintLetter objForm = new frmPrintLetter();
                Utility.GUIUtility.FeesList = new ArrayList();
                foreach (var i in objList)
                {
                    Utility.GUIUtility.FeesList.Add(i.id);
                }
                objForm.ShowDialog();
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void chkSelect_CheckStateChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkSelect.CheckState == CheckState.Unchecked)
                {
                    for (int iCount = 0; iCount < grdMain.RowCount; iCount++)
                    {

                        grdMain[1, iCount].Value = "";
                    }

                }
                else
                {

                    for (int iCount = 0; iCount < grdMain.RowCount; iCount++)
                    {

                        grdMain[1, iCount].Value = "Checked";
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

     
           

    }
}
