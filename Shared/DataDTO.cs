using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class DataDTO
    {
        public EmployeeDTO Employee { get; set; }
        public List<EmployeeDTO> ListEmployees { get; set; }


        public string[] ListPositions { get; set; }
        public string[] ListBanks { get; set; }

        public IBankService Banks { get; set; }

        public string NameSertificate { get; set; }
        public string YearSertificate { get; set; }

        public string FieldScience { get; set; }
        public string ThemeDessertation { get; set; }
        public string YearOfDessertation { get; set; }


        /// <summary>
        /// Конструктор для передачи доп. информации о знании английского
        /// </summary>
        /// <param name="nameSertificate">Название сертификата</param>
        /// <param name="yearSertificate">Год получения</param>
        /// <param name="employee">Сотрудник для записи доп. информации</param>
        public DataDTO(string nameSertificate, string yearSertificate, EmployeeDTO employee)
        {
            NameSertificate = nameSertificate;
            YearSertificate = yearSertificate;
            Employee = employee;
        }

        /// <summary>
        /// Конструктор для передачи доп. информации о ученой степени
        /// </summary>
        /// <param name="field">Область науки</param>
        /// <param name="theme">Тема диссертации</param>
        /// <param name="year">Год защиты</param>
        /// <param name="employee">Сотрудник для записи доп. информации</param>
        public DataDTO(string field, string theme, string year, EmployeeDTO employee)
        {
            FieldScience = field;
            ThemeDessertation = theme;
            YearOfDessertation = year;
            Employee = employee;
        }

        /// <summary>
        /// Конструктор для передачи списка сотрудников
        /// </summary>
        /// <param name="employees">список</param>
        public DataDTO(List<EmployeeDTO> employees)
        {
            ListEmployees = employees;
        }


        /// <summary>
        /// Конструктор загрузки приложения
        /// </summary>
        /// <param name="listPosition">список должностей</param>
        /// <param name="listBanks">список банков</param>
        public DataDTO(string[] listPosition, string[] listBanks)
        {
            ListPositions = listPosition;
            ListBanks = listBanks;
        }
    }
}
