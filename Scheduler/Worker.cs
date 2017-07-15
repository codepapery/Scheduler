using System;
using System.ComponentModel;

namespace Scheduler
{
    class Worker : INotifyPropertyChanged
    {
        private string mSchedule;
        public int ID { get; protected set; }
        public DateTime StartShift { get; protected set; }
        public DateTime EndShift { get; protected set; }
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

        public Worker(int ID, string FullName, string Schedule)
        {
            this.ID = ID;
            this.FullName = FullName;
            this.Schedule = Schedule;
            StartShift = EndShift = DateTime.Today;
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
                        if (StartShift.Add(ts) < StartShift || StartShift == DateTime.Today)
                            StartShift = DateTime.Today.Add(ts);
                        dStart += ts.TotalHours;
                        ts = TimeSpan.Parse(str.Substring(offset + 1));
                        if (EndShift.Add(ts) < EndShift || EndShift == DateTime.Today)
                            EndShift = DateTime.Today.Add(ts);
                        dEnd += ts.TotalHours;
                        FRV += dEnd - dStart;
                        dEnd = dStart = 0;
                    }
                }
                catch (Exception)
                {
                    FRV = -1;
                }

            }
        }
    }
}
