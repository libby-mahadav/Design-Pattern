using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine
{
    public interface IPrototype<T>
    {
        T Clone();
    }
}
