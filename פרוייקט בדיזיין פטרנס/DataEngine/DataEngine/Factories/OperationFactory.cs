using DataEngine.Conditions;
using DataEngine.Models;
using DataEngine.Observers;
using DataEngine.Operations;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Factories
{
    public class OperationFactory
    {
        private readonly DataChangeNotifier _notifier;
        public OperationFactory(DataChangeNotifier notifier)
        {
            _notifier = notifier;
        }
        public InsertOperation CreateInsertOperation(Table table, Row row)
        {
            return new InsertOperation(table, row, _notifier);
        }

        public QueryOperation CreateQueryOperation(Table table, ICondition condition)
        {
            return new QueryOperation(table, condition);
        }

        public UpdateOperation CreateUpdateOperation(
            Table table,
            ICondition condition,
            Dictionary<string, object> newValues)
        {
            return new UpdateOperation(table, condition, newValues, _notifier);
        }

        public DeleteOperation CreateDeleteOperation(Table table, ICondition condition)
        {
            return new DeleteOperation(table, condition, _notifier);
        }
    }
}
}
