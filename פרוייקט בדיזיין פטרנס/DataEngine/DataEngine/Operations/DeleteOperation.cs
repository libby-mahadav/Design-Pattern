using DataEngine.Conditions;
using DataEngine.Models;
using DataEngine.Observers;

namespace DataEngine.Operations;

public class DeleteOperation : AbstractOperation
{
    private readonly Table _table;
    private readonly ICondition _condition;
    private readonly DataChangeNotifier _notifier;

    public DeleteOperation(Table table, ICondition condition, DataChangeNotifier _notifier )
    {
        _table = table;
        _condition = condition;
        _notifier = _notifier ?? throw new ArgumentNullException();
    }

    protected override void Validate()
    {
        if (_condition == null)
            throw new Exception("Condition cannot be null.");
    }

    protected override List<Row> ExecuteInternal()
    {
        var rowsToDelete = _table.Rows
            .Where(row => _condition.Evaluate(row))
            .ToList();

        foreach (var row in rowsToDelete)
        {
            _table.RemoveRow(row);
        }

        return rowsToDelete;
    }
}