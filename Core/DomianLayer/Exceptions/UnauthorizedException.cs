using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomianLayer.Exceptions
{
    public sealed  class UnauthorizedException(string message="Invaild Email Or Password"):Exception(message)
    {
    }
}
