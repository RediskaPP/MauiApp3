using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MauiApp2.Controls
{
    internal class Project
    {
        string name = "";
        double cost = 0;
        bool isActive = false;
        public string Name 
        {
            get => name;
            set
            {
                if(name != value)
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool IsActive
        {
            get => isActive;
            set
            {
                if (isActive != value)
                {
                    isActive = value;
                    OnPropertyChanged();

                }
            }
        }
        public double Cost 
        {
            get => cost;
            set
            {
                if (cost != value)
                {
                    cost = value;
                    OnPropertyChanged();

                }
            }
        }
        public PropertyChangingEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangingEventArgs(prop));
        }
    }
}
