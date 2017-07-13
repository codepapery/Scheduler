using System.Collections.Generic;

namespace Scheduler
{
    public struct SettingsStruct
    {
        public string fnSchedule;
        public string fnListNameS;

        public SettingsStruct(string fnSchedule, string fnListNameS)
        {
            this.fnSchedule = fnSchedule;
            this.fnListNameS = fnListNameS;
        }

        public List<string> ToFile()
        {
            List<string> ToWrite = new List<string>();
            ToWrite.Add(fnSchedule);
            ToWrite.Add(fnListNameS);
            return ToWrite;
        }

        public void FromFile(List<string> data)
        {
            fnSchedule = data[0];
            fnListNameS = data[1];
        }
    }
}
