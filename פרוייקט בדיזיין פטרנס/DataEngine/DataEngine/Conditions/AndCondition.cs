using DataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Conditions
{
    public class AndCondition:ICondition
    {
        private readonly ICondition _left;
        private readonly ICondition _right;

        public AndCondition(ICondition left, ICondition right)
        {
            _left = left;
            _right = right;
        }

        public bool Evaluate(Row row)
        {
            return _left.Evaluate(row) && _right.Evaluate(row);
        }
    }
}
