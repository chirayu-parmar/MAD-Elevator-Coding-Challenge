using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp.repository
{
    internal class CsvDataValidationException : Exception
    {
        public CsvDataValidationException(string message) : base(message) { }
    }
}
