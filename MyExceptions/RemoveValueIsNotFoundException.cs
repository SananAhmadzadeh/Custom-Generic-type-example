using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericExample.MyExceptions
{
    public class RemoveValueIsNotFoundException: Exception 
    {
        public RemoveValueIsNotFoundException(string message) : base(message) { }
    }
}
