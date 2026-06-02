using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Models
{
    public class Row
    {
        private readonly Dictionary<string, object> _values = new();
        public IReadOnlyDictionary<string, object> Values => _values;
    
        public void SetValue(string columnName, object value)
        {
            _values[columnName] = value;
        }
        public object GetValue(string columnName)
        {
            if (!_values.ContainsKey(columnName))
                throw new Exception($"Column '{columnName}' does not exist in row.");
            return _values[columnName];
        }
    
        public Row Clone()
        {
            var row = new Row();
            foreach( var pair in Values)
            {
                row.SetValue(pair.Key, pair.Value);
            }
            return row;
        }

    }
}
