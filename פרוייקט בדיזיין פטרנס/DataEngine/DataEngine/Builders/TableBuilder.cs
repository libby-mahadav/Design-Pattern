using DataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Builders
{
    public class TableBuilder
    {
        private readonly string _tableName;
        private readonly Schema _schema;

        public TableBuilder(string tableName)
        {
            _tableName = tableName;
            _schema = new Schema();
        }

        public TableBuilder AddColumn(string name, DataType dataType)
        {
            _schema.AddColumn(new Column(name, dataType));

            return this;
        }
        public Table Build()
        {
            return new Table(_tableName, _schema);
        }
    }
}