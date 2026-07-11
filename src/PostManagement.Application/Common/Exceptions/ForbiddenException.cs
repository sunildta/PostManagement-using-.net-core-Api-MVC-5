using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostManagement.Application.Common.Exceptions;

public class  ForbiddenException : ApiException 
{
    public ForbiddenException(string message) : base(message,403) { }
    
}
