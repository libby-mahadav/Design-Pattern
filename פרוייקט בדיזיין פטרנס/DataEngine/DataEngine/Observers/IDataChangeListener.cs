using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Observers
{
    public interface IDataChangeListener
    {
        void OnDataChanged(DataChangeEvent dataChangeEvent);
    }
}
