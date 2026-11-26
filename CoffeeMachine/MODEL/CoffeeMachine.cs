using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MODEL
{
    public class CoffeeMachine : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
