using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Collections;

namespace EdoftExpress.Utility
{
  public static   class Converter
    {
      public static System.Data.DataTable ConvertIlistToDataTable(IList objList)
      {
          DataTable objTab = new DataTable();
          Hashtable objHash;
          if (objList.Count > 0)
          {
              objHash = (Hashtable)objList[0];
              DataRow objRow;
              foreach (string objKey in objHash.Keys)
              {
                  objTab.Columns.Add(objKey);
              }
              for (int iLoop = 0; iLoop < objList.Count; iLoop++)
              {
                  objHash = (Hashtable)objList[iLoop];
                  objRow = objTab.NewRow();
                  foreach (string objKey in objHash.Keys)
                  {
                      objRow[objKey] = objHash[objKey];
                  }
                  objTab.Rows.Add(objRow);
              }
          }
              return objTab;
          
      }
    
    }
}
