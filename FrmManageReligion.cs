using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using DataLayer;
using Utility;

namespace EdoftExpress
{
    public partial class FrmManageReligion : EdoftExpress.frmTemplateDetail
    {
        DomainContext objContext = new DomainContext(new ManageInstitute());

        public FrmManageReligion()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            try
            {
                objContext = new DomainContext(new ManageInstitute());
                if (GlobalVariabel.iReligionId == 0)
                {
                   
                    objContext.AddField(EntityMapper.Religion.DESCRIPTION,Convert.ToString(txtDescription.Text));
                    objContext.AddRecord(EntityMapper.Entities.RELIGION);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.YES);
                    GlobalVariabel.iReligionId = Convert.ToInt32(objContext.BusinessObject.ConvertManageInstitute().ID);
                    MessageBox.Show("Record saved successfully.");
                }
                else
                {
                    objContext.AddField(EntityMapper.Religion.RELIGIONID, Convert.ToInt32(GlobalVariabel.iReligionId));
                    objContext.AddField(EntityMapper.Religion.DESCRIPTION, Convert.ToString(txtDescription.Text));
                    objContext.AddRecord(EntityMapper.Entities.RELIGION);
                    objContext.Submit();
                    objContext.Update(UseTransaction.YES);
                    GlobalVariabel.iReligionId = Convert.ToInt32(objContext.BusinessObject.ConvertManageInstitute().ID);
                    MessageBox.Show("Record updated successfully.");

                }

            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally {
                objContext = null;
            
            
            }
       
        
        
        
        
        }

        private void btnSaveNew_Click(object sender, EventArgs e)
        {
            objContext = new DomainContext(new ManageInstitute());
            try
            {

                    objContext.AddField(EntityMapper.Religion.DESCRIPTION, Convert.ToString(txtDescription.Text));
                    objContext.AddRecord(EntityMapper.Entities.RELIGION);
                    objContext.Submit();
                    objContext.Insert(UseTransaction.YES);
                    GlobalVariabel.iReligionId = Convert.ToInt32(objContext.BusinessObject.ConvertManageInstitute().ID);
                    MessageBox.Show("Record saved successfully.");


            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally
            {
                objContext = null;


            }
       


        }

        private void FrmManageReligion_Load(object sender, EventArgs e)
        {
            objContext = new DomainContext(new ManageInstitute());
            try
            {
                if (GlobalVariabel.iReligionId != 0)
                {
                    objContext.AddField(EntityMapper.Religion.RELIGIONID, Convert.ToInt32(GlobalVariabel.iReligionId));
                    objContext.Load(EntityMapper.Entities.RELIGION, DomainMapper.GET_RELIGION_BY_ID);
                    txtDescription.Text = Convert.ToString(objContext.BusinessObject.DataList[0].ConvertReligion().Description);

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
