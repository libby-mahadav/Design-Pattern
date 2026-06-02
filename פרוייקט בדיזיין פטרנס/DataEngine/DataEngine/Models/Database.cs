using DataEngine.Conditions;
using DataEngine.Factories;
using DataEngine.Observers;
using DataEngine.Operations;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Models
{
    public class Database
    {
        private readonly Dictionary<string, Table> _tables = new();
        private readonly DataChangeNotifier _notifier;
        private readonly OperationFactory _operationFactory;

        public string Name { get; }
        public Database(string name, DataChangeNotifier notifier)
        {
            Name = name;
            _notifier = notifier;
            _operationFactory = new OperationFactory(notifier);

        }
        public void AddTable(Table table)
        {
            if (_tables.ContainsKey(table.Name))
                    throw new Exception($"Table '{table.Name}' already exists.");
         
            _tables[table.Name] = table;
        }

        public void RemoveTable(string tableName)
        {
            if (!_tables.ContainsKey(tableName))
                throw new Exception($"Table '{tableName}' does not exist.");
            _tables.Remove(tableName);
        }

        public Table GetTable(string tableName)
        {
            if (!_tables.ContainsKey(tableName))
                throw new Exception($"Table '{tableName}' does not exist.");

            return _tables[tableName];
        }


        public List<Row> Insert(string tableName, Row row)
        {
            var table = GetTable(tableName);
            return _operationFactory
                   .CreateInsertOperation(table, row)
                   .Execute();
        }

        public List<Row> Query(string tableName, ICondition condition)
        {
            var table = GetTable(tableName);

            return _operationFactory
        .CreateQueryOperation(table, condition)
        .Execute();
        }

        public List<Row> Update(
            string tableName,
            ICondition condition,
            Dictionary<string, object> newValues)
        {
            var table = GetTable(tableName);
            return _operationFactory
                .CreateUpdateOperation(table, condition, newValues)
                .Execute();
        }

        public List<Row> Delete(string tableName, ICondition condition)
        {
            var table = GetTable(tableName);

            return _operationFactory
      .CreateDeleteOperation(table, condition)
      .Execute();
        }

    }
}
