using DataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Conditions
{
    public class EqualsCondition : ICondition
    {
        private readonly string _columnName;
        private readonly object _expectedValue;

        public EqualsCondition(string columnName, object expectedValue)
        {
            _columnName = columnName;
            _expectedValue = expectedValue;
        }

        public bool Evaluate(Row row)
        {
            return row.GetValue(_columnName).Equals(_expectedValue);
        }
    }
}