using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomianLayer.Exceptions
{
    public sealed class UserNotFoundException(string Email):NotFoundException($"user with Email:{Email} in not found")
    {

    }
}
