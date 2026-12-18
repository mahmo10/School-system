using Microsoft.SqlServer.Server;
using System;
using System.Data;
using DataAccess;
using System.Collections.Generic;

namespace Business
{
    public class clsClasses
    {
        public static DataTable GetAllClasses()
        {
            return clsTeachers_DA.GetAllClasses();
        }

    }
}
