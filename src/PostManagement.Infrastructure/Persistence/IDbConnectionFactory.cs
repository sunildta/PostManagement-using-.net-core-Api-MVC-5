using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;

namespace PostManagement.Infrastructure.Persistence;

public interface  IDbConnectionFactory
{
    //Return an already opened connection to the database
    IDbConnection CreateConnection();
}