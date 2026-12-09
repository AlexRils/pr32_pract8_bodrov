using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace pr32_pract8trpo_borov
{
    public class Trening : INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new
            PropertyChangedEventArgs(propName));
        }


        private DateTime time;
        public DateTime Time { get { return time;  } set { time = value; OnPropertyChanged(); } }


        private string tip;
        public string Tip { get { return tip; } set { tip = value; OnPropertyChanged(); } }


        private int minute;
        public int Minute { get { return minute; } set { minute = value; OnPropertyChanged(); }}


        private string gruz;
        public string Gruz { get { return gruz; } set { gruz = value; OnPropertyChanged(); } }


        private string opisanie;
        public string Opisanie { get { return opisanie; } set { opisanie = value; OnPropertyChanged(); } }


}
}
