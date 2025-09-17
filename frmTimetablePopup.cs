using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using DataLayer;
using Utility;
using System.Collections;

namespace EdoftExpress
{
    public partial class frmTimetablePopup : Form
    {
    
        public frmTimetablePopup()
        {
            InitializeComponent();
        }

        private void frmTimetablePopup_Load(object sender, EventArgs e)
        {
            foreach (Control ctr in this.Controls)
            {
                foreach (Control ctr2 in ctr.Controls)
                {
                    Label lblTemp = ctr2 as Label;
                    if (lblTemp != null)
                    {
                       tlpT.SetToolTip(lblTemp, lblTemp.Tag.ToString());
                       lblTemp.ContextMenuStrip = contextMenuStripT;
                       lblTemp.MouseClick += new System.Windows.Forms.MouseEventHandler(lblTemp_MouseClick);
                       lblTemp.MouseLeave += new System.EventHandler(lblTemp_MouseLeave);
                       lblTemp.MouseMove += new MouseEventHandler(lblTemp_MouseMove);
                       // contextMenuStripT.Items.Add(lblTemp.Text);
                    }
                }
            }
         
        }

        private void lblTemp_MouseClick(object sender, MouseEventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            Hashtable objHash = new Hashtable();
         
            
           
                            objContext.AddField(EntityMapper.RoomTiming.ROOMTIMINGID, Convert.ToInt32(((Control)sender).Name));
                            objContext.Load(EntityMapper.Entities.ROOMTIMING, DomainMapper.GET_ROOMTIMING_BY_ROOMTIMINGIDT);
                            objHash = objContext.BusinessObject.DataList[0].ConvertHashTable();
                            contextMenuStripT.Items.Clear();
                            contextMenuStripT.Items.Add("Building: " + Convert.ToString(objHash["Building"]));
                            contextMenuStripT.Items.Add("Floor: " + Convert.ToString(objHash["Floor"]));
                            contextMenuStripT.Items.Add("Room: " + Convert.ToString(objHash["Room"]));
                            contextMenuStripT.Items.Add("Seating Capacity: " + Convert.ToString(objHash["SeatingCapacity"]));
                            contextMenuStripT.Items.Add("Total No. of Seats: " + Convert.ToString(objHash["TotalNoOfSeats"]));
                            contextMenuStripT.Items.Add("Area SqFt: " + Convert.ToString(objHash["AreaSqFt"]));
                            contextMenuStripT.Items.Add("Description: " + Convert.ToString(objHash["Description"]));
                          
                           ((Control)sender).Focus();
                     
                      
                       
               

           
        }
        private void lblTemp_MouseMove(object sender, EventArgs e)
        {
            DomainContext objContext = new DomainContext(new ManageInstitute());
            Hashtable objHash = new Hashtable();
          

       
                            objContext.AddField(EntityMapper.RoomTiming.ROOMTIMINGID, Convert.ToInt32(((Control)sender).Name));
                            objContext.Load(EntityMapper.Entities.ROOMTIMING, DomainMapper.GET_ROOMTIMING_BY_ROOMTIMINGIDT);
                            objHash = objContext.BusinessObject.DataList[0].ConvertHashTable();
                            contextMenuStripT.Items.Clear();
                            contextMenuStripT.Items.Add("Building: " + Convert.ToString(objHash["Building"]));
                            contextMenuStripT.Items.Add("Floor: " + Convert.ToString(objHash["Floor"]));
                            contextMenuStripT.Items.Add("Room: " + Convert.ToString(objHash["Room"]));
                            contextMenuStripT.Items.Add("Seating Capacity: " + Convert.ToString(objHash["SeatingCapacity"]));
                            contextMenuStripT.Items.Add("Total No. of Seats: " + Convert.ToString(objHash["TotalNoOfSeats"]));
                            contextMenuStripT.Items.Add("Area SqFt: " + Convert.ToString(objHash["AreaSqFt"]));
                            contextMenuStripT.Items.Add("Description: " + Convert.ToString(objHash["Description"]));
                          
         


        }

        private void lblTemp_MouseLeave(object sender, EventArgs e)
        {
          // contextMenuStripT.Hide();
        }

        private void contextMenuStripT_Opening(object sender, CancelEventArgs e)
        {
          
        }
    }
}
