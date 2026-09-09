using Shiv;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/Customer")]
    public class CustomerController : ApiController
    {
        [HttpPost]
        [Route("CustomerList")]
        public ExpandoObject CustomerList(Customer model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.Customers
                           where (model.CustomerId == d1.CustomerId || model.CustomerId == 0)
                           && (model.Status == d1.Status || model.Status == 0)
                           orderby d1.CustomerId descending
                           select new
                           {
                               d1.CustomerId,
                               d1.CustomerName,
                               d1.GSTNo,
                               d1.StateCode,
                               d1.MobileNo,
                               d1.AlternateNo,
                               d1.Email,
                               d1.FullAddress,
                               d1.Status,
                               StatusName = Enum.GetName(typeof(Status), d1.Status),
                               d1.UpdatedDate,
                           };

                ResponseMessage.CustomerList = list.ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("saveCustomer")]
        public ExpandoObject SaveCustomer(Customer model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                Customer Customer = null;
                if (model.CustomerId > 0)
                    Customer = dataContext.Customers.Where(x => x.CustomerId == model.CustomerId).First();
                else
                    Customer = new Customer();
                Customer.UpdatedDate = DateTime.Now;
                Customer.CustomerName = model.CustomerName;
                Customer.GSTNo = model.GSTNo;
                Customer.StateCode = model.StateCode;
                Customer.MobileNo = model.MobileNo;
                Customer.AlternateNo = model.AlternateNo;
                Customer.Email = model.Email;
                Customer.FullAddress = model.FullAddress;
                Customer.Status = model.Status;
                Customer.UpdatedBy = model.UpdatedBy;
                if (Customer.CustomerId == 0)
                    dataContext.Customers.InsertOnSubmit(Customer);
                dataContext.SubmitChanges();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("IX"))
                    ResponseMessage.Message = "This record is already exist";
                else
                    ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("deleteCustomer")]
        public ExpandoObject DeleteCustomer(Customer model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var Customer = dataContext.Customers.Where(x => x.CustomerId == model.CustomerId).First();
                dataContext.Customers.DeleteOnSubmit(Customer);
                dataContext.SubmitChanges();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("FK"))
                    ResponseMessage.Message = "This record is in use.so can't delete.";
                else
                    ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }
    }
}
