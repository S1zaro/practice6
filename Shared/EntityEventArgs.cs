using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class EntityEventArgs
    {
        public List<EmployeeDTO> Employees { get; set; }


        public EmployeeDTO Employee { get; set; }
        public string NameSertificate { get; set; }
        public string YearSertificate { get; set; }

        public string FieldScience { get; set; }
        public string ThemeDessertation { get; set; }
        public string YearOfDessertation { get; set; }
        public string Position { get; set; }
        public string Bank { get; set; }
        public string TypeInfo { get; set; }

        /// <summary>
        /// Конструктор для передачи данных на изменение банка
        /// </summary>
        /// <param name="bank">название нового банк</param>
        /// <param name="employee">сотрудник</param>
        public EntityEventArgs(string bank, EmployeeDTO employee)
        {
            Bank = bank;
            Employee = employee;
        }

        /// <summary>
        /// Конструктор для передачи измененного списка сотрудников
        /// </summary>
        /// <param name="employees">список</param>
        public EntityEventArgs(List<EmployeeDTO> employees)
        {
            Employees = employees;
        }

        /// <summary>
        /// Конструктор для передачи данных на добавление нового сотрудника
        /// </summary>
        /// <param name="position">должность</param>
        /// <param name="bank">банк</param>
        public EntityEventArgs(string position, string bank)
        {
            Position = position;
            Bank = bank;
        }

        /// <summary>
        /// Конструктор для передачи данных на добавление доп. инфы о знании Английского
        /// </summary>
        /// <param name="nameSertificate">Название</param>
        /// <param name="yearSertificate">Год получения</param>
        /// <param name="employee">сотрудник</param>
        public EntityEventArgs(string nameSertificate, string yearSertificate, EmployeeDTO employee)
        {
            NameSertificate = nameSertificate;
            YearSertificate = yearSertificate;
            Employee = employee;
            TypeInfo = "Английский";
        }

        /// <summary>
        /// Конструктор для передачи данных на добавление доп. инфы о получении степени
        /// </summary>
        /// <param name="field">область науки</param>
        /// <param name="theme">тема диссератации</param>
        /// <param name="year">год защиты</param>
        /// <param name="employee">сотрудник</param>
        public EntityEventArgs(string field, string theme, string year, EmployeeDTO employee)
        {
            FieldScience = field;
            ThemeDessertation = theme;
            YearOfDessertation = year;
            Employee = employee;
            TypeInfo = "Степень";
        }

    }
}
