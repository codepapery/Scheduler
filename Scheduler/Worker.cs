using System;
using System.ComponentModel;

namespace Scheduler
{
    class Worker : INotifyPropertyChanged
    {
        private string mSchedule;
        public string FullName { get; protected set; }
        public double FRV { get; set; }
        public string Schedule
        {
            get { return mSchedule; }
            set
            {
                mSchedule = value;
                OnPropertyChanged("Schedule");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            var propertyChanged = PropertyChanged;
            if (propertyChanged != null)
            {
                propertyChanged(this, new PropertyChangedEventArgs(propertyName));
                CalculatingFRV();
            }
        }

        public Worker(string FullName, string Schedule)
        {
            this.FullName = FullName;
            this.Schedule = Schedule;
            CalculatingFRV();
        }

        private void CalculatingFRV()
        {
            if (Schedule != " ")
            {
                try
                {
                    string temp, part1, part2;
                    double dStart, dEnd;
                    bool fSearch = true;
                    FRV = 0;
                    if (Schedule.IndexOf('/') != -1)
                    {
                        int idx = Schedule.IndexOf('/');
                        part1 = Schedule.Substring(0, idx);
                        part2 = Schedule.Substring(idx + 1);
                    }
                    else
                    {
                        part1 = part2 = Schedule;
                    }
                    while (fSearch)
                    {
                        int idx1 = part1.IndexOf(':');
                        dStart = Convert.ToDouble(part1.Substring(0, idx1));
                        int idx2 = part1.IndexOf('-');
                        dStart += Convert.ToDouble(part1.Substring(idx1 + 1, idx2 - idx1 - 1)) / 60.0;
                        temp = part1.Substring(idx2 + 1);
                        idx1 = temp.IndexOf(':');
                        dEnd = Convert.ToDouble(temp.Substring(0, idx1));
                        dEnd += Convert.ToDouble(temp.Substring(idx1 + 1)) / 60.0;
                        FRV += dEnd - dStart;
                        if (part1 != part2) part1 = part2;
                        else fSearch = false;
                    }
                    if (FRV >= 4.5 && FRV < 9) FRV -= 0.5;
                    else if (FRV >= 9) FRV -= 1;
                }
                catch (Exception)
                {
                    FRV = -1;
                }

            }
        }
    }
}
}
