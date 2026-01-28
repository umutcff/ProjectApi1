using System;
using System.Collections.Generic;
using System.Text;

namespace Project1.Business.Exceptions
{
    public class NotFoundException(string message="object is not found"):Exception(message)
    {
    }
}
