using ExcelOperations.Objects;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExcelOperations.Operations
{
    public class Operations1
    {
        public Operations1() 
        {
            var file = new FileInfo(@"");
            Employe employe = new Employe();
            List<Employe> employees = new List<Employe>();


            using( var package = new ExcelPackage(file))
            {
                var worksheet = package.Workbook.Worksheets.Add("Employees");
                worksheet.Cells[1, 1].Value = "ID";
                worksheet.Cells[1, 2].Value = "Name";
                worksheet.Cells[1, 3].Value = "City";
                worksheet.Cells[1, 4].Value = "Salary";
                worksheet.Cells[1, 5].Value = "Age";
                int row = 2;
                foreach(var emp in employees)
                {
                    worksheet.Cells[row, 1].Value = emp.ID;
                    worksheet.Cells[row, 2].Value = emp.Name;
                    worksheet.Cells[row, 3].Value = emp.City;
                    worksheet.Cells[row, 4].Value = emp.Salary;
                    worksheet.Cells[row, 5].Value = emp.Age;
                    row++;
                }
                package.Save();
            }




        }



    }
}
