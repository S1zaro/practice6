using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface IView
    {
        /// <summary>
        /// Метод перерисовки окна
        /// </summary>
        /// <param name="info">обновленные данные</param>
        void RedrawForm(DataDTO info);

        /// <summary>
        /// Событие о добавлении сотрудника
        /// </summary>
        event Action<EntityEventArgs> AddEmployeeEvent;
        
        /// <summary>
        /// Событие о добавлении доп. информации сотруднику
        /// </summary>
        event Action<EntityEventArgs> AddInformationEvent;

        /// <summary>
        /// Событие о смене банка сотрудника
        /// </summary>
        event Action<EntityEventArgs> ChangeBankEvent;

    }
}
