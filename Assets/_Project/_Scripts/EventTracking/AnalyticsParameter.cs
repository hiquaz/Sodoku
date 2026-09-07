using System;

namespace Meowdoku.Analytics
{
    [Serializable]
    public struct AnalyticsParameter
    {
        public string name;
        public string stringValue;
        public long integerValue;
        public bool isString;

        public AnalyticsParameter(string name, string value)
        {
            this.name = name;
            stringValue = value;
            integerValue = 0;
            isString = true;
        }

        public AnalyticsParameter(string name, int value)
        {
            this.name = name;
            stringValue = null;
            integerValue = value;
            isString = false;
        }
    }
}
