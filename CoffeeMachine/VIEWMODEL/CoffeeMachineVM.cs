using MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace VIEWMODEL
{
    public class CoffeeMachineVM : INotifyPropertyChanged
    {
        #region ----- ATTRIBUTS ----
        private CoffeeMachine model;

        #endregion

        #region ----- CONSTRUCTOR -----
        /// <summary>
        /// Initializes CoffeeMachine view model instance
        /// </summary>
        /// <param name="model">coffee machine model</param>
        public CoffeeMachineVM(CoffeeMachine model)
        {
            this.model = model;
        }
        #endregion


        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
