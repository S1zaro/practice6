using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public interface ILogic
    {
        /// <summary>
        /// Событие о изменении данных модели
        /// </summary>
        event Action<EntityEventArgs> DataChanged;

        /// <summary>
        /// Метод получения списка должностей
        /// </summary>
        /// <returns>список</returns>
        string[] GetPositions();

        /// <summary>
        /// Метод получения списка банков
        /// </summary>
        /// <returns>список</returns>
        string[] GetBank();

        /// <summary>
        /// Метод добавления сотрудника
        /// </summary>
        /// <param name="posit">должность</param>
        /// <param name="bank">банк</param>
        void AddEmployee(string posit, string bank);


        /// <summary>
        /// Метод добавления доп. информации о сотруднике
        /// </summary>
        /// <param name="info">тип доп. информация</param>
        /// <param name="data">данные доп. информации с сотрудником</param>
        void FillInformation(string info, DataDTO data);

        /// <summary>
        /// Метод изменения банка сотрудника
        /// </summary>
        /// <param name="bank">банк</param>
        /// <param name="id">Id сотрудника</param>
        void ChangeBank(string bank, int id);
    }
}
