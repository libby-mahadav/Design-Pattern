using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Observers
{
    public class DataChangeEvent
    {
        public string TableName { get;}
        public string OperationType { get; }
        public int AffectedRows { get;}

        public DataChangeEvent(string tableName, string operationType, int affectedRows)
        {
            TableName = tableName;
            OperationType = operationType;
            AffectedRows = affectedRows;
        }
    }
}
