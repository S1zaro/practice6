using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Shared;

namespace BusinessLogic
{
    public class Logic : ILogic
    {
        public event Action<EntityEventArgs> DataChanged;
        private List<Employee> Employees = new List<Employee>();
        private static IBankService SberbankBank = new Sberbank();
        private static IBankService GazprombankBank = new Gazprombank();
        private string[] Positions = { "Инженер", "Менеджер", "Ученый" };
        private string[] Bank = { "Сбербанк", "Газпромбанк" };

        private Dictionary<string, IBankService> banks = new Dictionary<string, IBankService>()
        {
            {"Сбербанк", SberbankBank },
            {"Газпромбанк",GazprombankBank }
        };

        public List<EmployeeDTO> GetDTO()
        {
            List<EmployeeDTO> employees = new List<EmployeeDTO>();
            foreach (var item in Employees)
            {
                EmployeeDTO employee = new EmployeeDTO(item.Id,item.Name, item.BaseSalary, item.BankService, item.GetInfo());
                employees.Add(employee);
            }
            return employees;
        }
        public string[] GetPositions()
        {
            return Positions;
        }
        public string[] GetBank()
        {
            return Bank;
        }

        public void AddEmployee(string posit, string bank)
        {
            Employee employee = null;
            switch (posit)
            {
                case "Инженер":
                    employee = new Engineer(banks[bank],Employees.Count);
                    break;
                case "Менеджер":
                    employee = new Manager(banks[bank],Employees.Count);
                    break;
                case "Ученый":
                    employee = new Scientist(banks[bank], Employees.Count);
                    break;
            }
            Employees.Add(employee);
            DataChanged?.Invoke(new EntityEventArgs(GetDTO()));
        }

        public void FillInformation(string info, DataDTO data)
        {
            Employee employee = Employees[data.Employee.Id];
            switch (info)
            {
                case "Английский":
                    employee = new IntermediateEnglishSertificate(employee, employee.BankService, data.NameSertificate, data.YearSertificate,employee.Id);
                    break;
                case "Степень":
                    employee = new AcademicDegree(employee, employee.BankService, data.FieldScience, data.ThemeDessertation, data.YearOfDessertation, employee.Id);
                    break;
            }
            Employees[data.Employee.Id] = employee;
            DataChanged?.Invoke(new EntityEventArgs(GetDTO()));
        }

        public void ChangeBank(string bank, int id)
        {
            Employees[id].BankService = banks[bank];
            DataChanged?.Invoke(new EntityEventArgs(GetDTO()));
        }
    }
}
