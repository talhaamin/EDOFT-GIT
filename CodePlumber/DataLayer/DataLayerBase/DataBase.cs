using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Xml.Linq;
using System.Collections.Generic;
using DataLayer;
/// <summary>
/// Summary description for DataBase
/// </summary>
namespace DataLayer
{

    public class DataBase
    {
        #region Protected Members
            protected IQueryable _Query;
        #endregion

        public DataBase()
        {
        
        }
        ~DataBase()
        {
        
        }


    }
}