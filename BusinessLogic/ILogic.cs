using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public interface ILogic
    {
        event Action<EntityEventArgs> DataChanged;
        string[] GetPositions();
        string[] GetBank();
        void AddEmployee(string posit, string bank);

        void FillInformation(string info, DataDTO data);

        void ChangeBank(string bank, int id);
    }
}
