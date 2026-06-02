using DataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Conditions
{
    public interface ICondition
    {
        bool Evaluate(Row row);

    }
}
