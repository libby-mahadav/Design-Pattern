using DataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Operations
{
    public abstract class AbstractOperation : IOperation
    {
        public List<Row> Execute()
        {
            Validate();
            return ExecuteInternal();
        }

        protected abstract void Validate();

        protected abstract List<Row> ExecuteInternal();
    }
}
