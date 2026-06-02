using System;
using System.Collections.Generic;
using System.Text;

namespace DataEngine.Models
{
    public class Column
    {
        public string Name { get;}
        public DataType DataType { get; set; }

        public Column(string name, DataType dataType)
        {
            Name = name;
            DataType = dataType;
        }
    }
}
