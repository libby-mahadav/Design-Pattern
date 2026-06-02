using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Models
{
    public class Schema
    {
        private readonly List<Column> _columns = new();
        public IReadOnlyList<Column> Columns => _columns;

        public void AddColumn(Column column )
        {
            if (_columns.Any(c => c.Name == column.Name))
                throw new Exception($"Column '{column.Name}' already exists.");

            _columns.Add(column);
        }
        public bool HasColumn(string columnName)
        {
            return _columns.Any(c => c.Name == columnName);
        }

        public Column GetColumn(string columnName)
        {
            return _columns.FirstOrDefault(c => c.Name == columnName)
                ?? throw new Exception($"Column '{columnName}' does not exists.");
        }

        public Schema Clone()
        {
            var schema = new Schema();

            foreach (var column in Columns)
            {
                schema.AddColumn(
                    new Column(
                        column.Name,
                        column.DataType));
            }

            return schema;
        }
    }
}
