using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace EdoftExpress
{
    public static class ReportHelper
    {
        public static void LoadReport(ReportViewer objViewer, String DataSourceName, IList DataSourceValue, String ReportPath, ReportParameter[] Paramo, int Count, string shortpath)
        {
            objViewer.LocalReport.DataSources.Clear();
            objViewer.Reset();
            objViewer.LocalReport.ReportPath = ReportPath;
            objViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource(DataSourceName, DataSourceValue));
            Paramo[0] = new ReportParameter("Param", shortpath);
            objViewer.LocalReport.SetParameters(Paramo);
            objViewer.RefreshReport();
            objViewer.Visible = true;
        }
    }
}
