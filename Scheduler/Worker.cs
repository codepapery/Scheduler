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
                    double dStart = 0, dEnd = 0;
                    FRV = 0;
                    string[] result = Schedule.Split('/');
                    foreach (string str in result)
                    {
                        int offset = str.IndexOf('-');
                        TimeSpan ts = TimeSpan.Parse(str.Substring(0, offset));
                        dStart += ts.TotalHours;
                        ts = TimeSpan.Parse(str.Substring(offset + 1));
                        dEnd += ts.TotalHours;
                        FRV += dEnd - dStart;
                        dEnd = dStart = 0;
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
