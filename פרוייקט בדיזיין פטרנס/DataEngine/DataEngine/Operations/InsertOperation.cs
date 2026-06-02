using DataEngine.Models;
using DataEngine.Observers;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Operations;
 
   public class InsertOperation : AbstractOperation
    {
        private readonly Table _table;
        private readonly Row _row;
    private readonly DataChangeNotifier _notifier;


    public InsertOperation(Table table, Row row, DataChangeNotifier _notifier)
        {
            _table = table;
            _row = row;
        _notifier = _notifier ?? throw new ArgumentNullException();

    }

    protected override void Validate()
        {
            foreach (var value in _row.Values)
            {
                if (!_table.Schema.HasColumn(value.Key))
                    throw new Exception($"Column '{value.Key}' does not exist in table '{_table.Name}'.");
            }
        }

        protected override List<Row> ExecuteInternal()
        {
            _table.AddRow(_row);
            return new List<Row> { _row };
        }
    }