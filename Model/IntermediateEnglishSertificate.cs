using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Shared;
using System.Threading.Tasks;

namespace Model
{
    public class IntermediateEnglishSertificate : EmployeeDecorator
    {
        public string SertificateName { get; set; }
        public string DateGetSertificate { get; set; }
        public IntermediateEnglishSertificate(Employee employee, IBankService bankService,string sertificateName,string dateSertificate, int id) : base(employee,bankService, id)
        {
            SertificateName = sertificateName;
            DateGetSertificate = dateSertificate;
        }

        public override string GetInfo()
        {
            return Employee.GetInfo() + $" + с знанаем английского уровня Intermediate. Сертификат от {SertificateName} полученный {DateGetSertificate}";
        }
    }
}
