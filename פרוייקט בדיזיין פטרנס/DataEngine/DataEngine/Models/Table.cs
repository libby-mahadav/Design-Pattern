using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Models
{
    public class Table
    {

        private readonly List<Row> _rows = new();

        public string Name { get; }
        public Schema Schema { get; }
        public IReadOnlyList<Row> Rows => _rows;
    public Table(string name, Schema schema) 
        {
            Name = name;
            Schema = schema;
        }

        public void AddRow(Row row)
        {
            _rows.Add(row);
        }
        public void RemoveRow(Row row)
        {
            _rows.Remove(row);
        }

        public Table Clone()
        {
            var clonedSchema = Schema.Clone();

            var clonedTable =
                new Table(Name + "_Clone", clonedSchema);


            foreach (var row in Rows)
            {
                clonedTable.AddRow(row.Clone());
            }

            return clonedTable;

        }
    }
}
