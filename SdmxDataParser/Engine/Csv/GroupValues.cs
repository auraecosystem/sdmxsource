using System;
using System.Collections.Generic;
using System.Linq;

namespace Org.Sdmxsource.Sdmx.DataParser.Engine.Csv
{
    internal class GroupValues
    {
        public List<KeyValuePair<string,string>> Key { get; set; }
        public List<KeyValuePair<string,string>> Attributes { get; set; }

        internal bool IsRelevant(GroupValues seriesKey)
        {
            return Key.Intersect(seriesKey.Key).SequenceEqual(Key);
        }
    }
}