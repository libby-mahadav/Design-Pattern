using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Observers
{
    public class LoggerListener : IDataChangeListener
    {
        public void OnDataChanged(DataChangeEvent dataChangeEvent) {
            Console.WriteLine(
                $"[LOG] {dataChangeEvent.OperationType} on table '{dataChangeEvent.TableName}'," +
                $"affected rows : {dataChangeEvent.AffectedRows}");
        }
    }
}
