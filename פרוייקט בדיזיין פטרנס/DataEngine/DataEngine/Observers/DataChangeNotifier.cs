using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Observers
{
    public class DataChangeNotifier
    {
        private readonly List<IDataChangeListener> _listeners = new();
        public void Subscribe(IDataChangeListener listener)
        {
            _listeners.Add(listener);
        }

        public void Notify(DataChangeEvent dataChangeEvent)
        {
            foreach (var listener in _listeners)
            {
                listener.OnDataChanged(dataChangeEvent);
            }
        }
    }
}
