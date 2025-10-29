using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomianLayer.Exceptions
{
    public abstract class NotFoundException(string Message):Exception(Message)
    {
    }
}
