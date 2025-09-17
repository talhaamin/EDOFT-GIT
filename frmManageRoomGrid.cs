using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DomainLayer;
using Utility;


namespace EdoftExpress
{
    public partial class frmManageRoomGrid : EdoftExpress.frmTemplateGrid
    {
        public frmManageRoomGrid()
        {
            InitializeComponent();
        }

        private void frmManageRoomGrid_Load(object sender, EventArgs e)
        {
            EdoftExpress.Utility.GUIUtility.FormOpen = 8;
            _Parent = this.MdiParent;
            _FormName = this.Name;
            btnMainBar.Text = "Room";
            this.WindowState = FormWindowState.Maximized;
            DomainContext objContext = new DomainContext(new ManageInstitute());
            grdMain.DataSource = objContext.Load(EntityMapper.Entities.ROOM, DomainMapper.GET_ROOMS);
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelUpper.Panel1Collapsed = false;
            objForm1.spltPanelMiddle.Panel2Collapsed = false;
            for (int i = 0; i < grdMain.Columns.Count; i++)
            {
                if (i != 1 && i != 2 && i != 3 && i != 4 && i != 5 && i != 6 && i != 7 )
                { grdMain.Columns[i].Visible = false; }
                else
                {
                    grdMain.Columns[i].Width = 880/ 7;
                }


            }
            this.ParentForm.Tag = "               ---Select One---     ,Institute Name,Branch Name,Building Name,Floor,Room,Seating Capacity,Toatal No. of Seats";
            objForm1.cmbFind.Items.Clear();
            objForm1.cmbFind.Items.Add("               ---Select One---     ");
            objForm1.cmbFind.Items.Add("Institute Name");
            objForm1.cmbFind.Items.Add("Branch Name");
            objForm1.cmbFind.Items.Add("Building Name");
            objForm1.cmbFind.Items.Add("Floor");
            objForm1.cmbFind.Items.Add("Room");
            objForm1.cmbFind.Items.Add("Seating Capacity");
            objForm1.cmbFind.Items.Add("Toatal No. of Seats");
            if (grdMain.RowCount > 0)
            {
                EdoftExpress.GlobalVariabel.MaxCapacity = grdMain[8, 0].Value.ConvertDecimal();
                EdoftExpress.GlobalVariabel.MaxSeats = grdMain[10, 0].Value.ConvertDecimal();
            }
            objForm1.cmbFind.SelectedIndex = 0;
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmManageRoomGrid_FormClosing(object sender, FormClosingEventArgs e)
        {
            MainWindow objForm1 = (MainWindow)this.ParentForm;
            objForm1.spltPanelMiddle.Panel2Collapsed = true;
        }
    }
}
