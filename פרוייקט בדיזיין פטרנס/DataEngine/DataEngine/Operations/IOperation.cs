using DataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Operations
{
    public interface IOperation
    {
        List<Row> Execute();

    }
}
