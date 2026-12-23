using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace Presenter
{
    public class MainPresenter
    {
        private ILogic logic;
        private IView view;

        public MainPresenter(IView view, ILogic logic)
        {
            this.view = view;
            this.logic = logic;
            logic.DataChanged += Redraw;
            view.AddEmployeeEvent += AddEmployee;
            view.AddInformationEvent += AddInformation;
            view.ChangeBankEvent += ChangeBank;
        }

        private void Redraw(EntityEventArgs args)
        {
            DataDTO data = new DataDTO(args.Employees);
            view.RedrawForm(data);
        }

        private void AddEmployee(EntityEventArgs args)
        {
            logic.AddEmployee(args.Position, args.Bank);
        } 

        private void AddInformation(EntityEventArgs args)
        {
            DataDTO data = null;
            switch (args.TypeInfo)
            {
                case "Английский":
                    data = new DataDTO(args.NameSertificate, args.YearSertificate, args.Employee);
                    break;
                case "Степень":
                    data = new DataDTO(args.FieldScience, args.ThemeDessertation, args.YearOfDessertation, args.Employee);
                    break;
            }
            logic.FillInformation(args.TypeInfo, data);
        }

        private void ChangeBank(EntityEventArgs args)
        {
            logic.ChangeBank(args.Bank, args.Employee.Id);
        }
    }
}
