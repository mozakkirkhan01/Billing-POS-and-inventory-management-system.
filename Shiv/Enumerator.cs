using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shiv
{
    public enum ItemType
    {
        Stitch = 1,
        UnStitch = 2
    }
    public enum SellingStatus
    {
        Sold = 1,
        Return = 2
    }
    public enum Status
    {
        Active = 1,
        Inactive = 2
    }

    public enum EmployeeType
    {
        Admin = 1,
        Staff = 2,
        Accountant = 3,
        ComputerOperator = 4,
    }

    public enum PartyType
    {
        Registred = 1,
        Unregistred = 2
    }

    public enum LoginResult
    {
        Error = 1,
        WrongUserName = 2,
        AccountNotActive = 3,
        WrongPassword = 4,
        Successful = 5
    }

    public enum PaymentMode
    {
        CASH = 1,
        ONLINE = 2,
        CHEQUE = 3
    }

    public enum PaymentStatus
    {
        Paid = 1,
        Due = 2
    }
}
