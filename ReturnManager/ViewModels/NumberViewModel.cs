using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReturnManager.ViewModels
{
    public class NumberViewModel //Delvis MVVM, design mönster.
    {
        public int Number { get; set; } 

        public NumberViewModel(int startNumber = 0)
        {
            Number = startNumber;
        }

        public void IncreaseNumber()
        {
            if(Number < 99)
            {
                Number++;
            }
        }
        public void DecreaseNumber()
        {
            if(Number > 0)
            {
                Number--;
            }
        }
    }
}
