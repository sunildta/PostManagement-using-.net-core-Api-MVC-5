using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostManagement.Application.Common.Exceptions;

public class NotFoundException : ApiException
{
    public NotFoundException(string message) : base(message, 404) { }
}