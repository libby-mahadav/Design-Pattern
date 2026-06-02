using DataEngine.Conditions;
using DataEngine.Models;

namespace DataEngine.Operations;

public class QueryOperation : AbstractOperation
{
    private readonly Table _table;
    private readonly ICondition _condition;

    public QueryOperation(Table table, ICondition condition)
    {
        _table = table;
        _condition = condition;
    }

    protected override void Validate()
    {
        if (_condition == null)
            throw new Exception("Condition cannot be null.");
    }

    protected override List<Row> ExecuteInternal()
    {
        return _table.Rows
            .Where(row => _condition.Evaluate(row))
            .ToList();
    }
}