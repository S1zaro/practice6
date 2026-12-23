using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Shared;
using AISPractice6;
using System.Windows.Forms;
using Model;

namespace Presenter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ILogic logic = new Logic();
            DataDTO data = new DataDTO(logic.GetPositions(), logic.GetBank());
            var form = new Form1(data);
            MainPresenter presenter = new MainPresenter(form, logic);
            Application.Run(form);
        }
    }
}
