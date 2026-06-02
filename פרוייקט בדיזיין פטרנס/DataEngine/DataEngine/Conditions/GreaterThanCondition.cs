using DataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Conditions
{
    public class GreaterThanCondition : ICondition
    {
        private readonly string _columnName;
        private readonly int _value;

        public GreaterThanCondition(string columnName, int value)
        {
            _columnName = columnName;
            _value = value;
        }

        public bool Evaluate(Row row)
        {
            return (int)row.GetValue(_columnName) > _value;
        }

    }
}
