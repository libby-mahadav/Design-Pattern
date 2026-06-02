using DataEngine.Conditions;
using DataEngine.Models;
using DataEngine.Observers;

namespace DataEngine.Operations;

public class UpdateOperation : AbstractOperation
{
    private readonly Table _table;
    private readonly ICondition _condition;
    private readonly Dictionary<string, object> _newValues;
    private readonly DataChangeNotifier _notifier;

    public UpdateOperation(
        Table table,
        ICondition condition,
        Dictionary<string, object> newValues,
         DataChangeNotifier _notifier)
    {
        _table = table;
        _condition = condition;
        _newValues = newValues;
        _notifier = _notifier ?? throw new ArgumentNullException();

    }

    protected override void Validate()
    {
        if (_condition == null)
            throw new Exception("Condition cannot be null.");

        foreach (var value in _newValues)
        {
            if (!_table.Schema.HasColumn(value.Key))
                throw new Exception($"Column '{value.Key}' does not exist in table '{_table.Name}'.");
        }
    }

    protected override List<Row> ExecuteInternal()
    {
        var affectedRows = _table.Rows
            .Where(row => _condition.Evaluate(row))
            .ToList();

        foreach (var row in affectedRows)
        {
            foreach (var value in _newValues)
            {
                row.SetValue(value.Key, value.Value);
            }
        }

        return affectedRows;
    }
}