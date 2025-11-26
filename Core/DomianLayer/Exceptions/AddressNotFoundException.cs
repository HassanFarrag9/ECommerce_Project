using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomianLayer.Exceptions
{
    public sealed class AddressNotFoundException(string UserName):Exception($"User:{UserName} dosen't have Address")
    {
    }
}
