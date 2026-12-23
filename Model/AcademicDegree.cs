using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    public class AcademicDegree : EmployeeDecorator
    {
        public string ScienceFiled { get; set; }

        public string ThemeWork { get; set; }
        public string DateGetDegree { get; set; }
        public AcademicDegree(Employee employee, IBankService bankService, string scienceField, string themeWork,string dataGetDegree, int id) : base(employee, bankService, id)
        {
            ScienceFiled = scienceField;
            ThemeWork = themeWork;
            DateGetDegree = dataGetDegree;
        }

        public override string GetInfo()
        {
            return Employee.GetInfo() + $" + с ученой степенью в области {ScienceFiled} по теме {ThemeWork}. Дата получения {DateGetDegree}";
        }
    }
}
