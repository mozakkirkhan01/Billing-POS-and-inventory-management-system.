using Shiv;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web.Http;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/Supplier")]
    public class SupplierController : ApiController
    {
        [HttpPost]
        [Route("SupplierList")]
        public ExpandoObject SupplierList(Supplier model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.Suppliers
                           where (model.SupplierId == d1.SupplierId || model.SupplierId == 0)
                           && (model.Status == d1.Status || model.Status == 0)
                           orderby d1.SupplierId descending
                           select new
                           {
                               d1.SupplierId,
                               d1.CompanyName,
                               d1.ContactPersonName,
                               d1.GSTNo,
                               d1.StateCode,
                               d1.MobileNo,
                               d1.Email,
                               d1.FullAddress,
                               d1.AccountHolderName,
                               d1.BankName,
                               d1.AccountNumber,
                               d1.IFSCCode,
                               d1.BranchName,
                               d1.Status,
                               StatusName = Enum.GetName(typeof(Status), d1.Status),
                               d1.UpdatedDate,
                           };

                ResponseMessage.SupplierList = list.ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("saveSupplier")]
        public ExpandoObject SaveSupplier(Supplier model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                model.AccountHolderName = model.AccountHolderName?.Trim();
                model.BankName = model.BankName?.Trim();
                model.AccountNumber = model.AccountNumber?.Trim();
                model.IFSCCode = model.IFSCCode?.Trim().ToUpperInvariant();
                model.BranchName = model.BranchName?.Trim();
                if ((model.AccountHolderName?.Length ?? 0) > 250 ||
                    (model.BankName?.Length ?? 0) > 250 ||
                    (model.AccountNumber?.Length ?? 0) > 50 ||
                    (model.BranchName?.Length ?? 0) > 250)
                {
                    ResponseMessage.Message = "Bank details exceed the allowed field lengths.";
                    return ResponseMessage;
                }
                if (!string.IsNullOrEmpty(model.IFSCCode) &&
                    !Regex.IsMatch(model.IFSCCode, @"\A[A-Z]{4}0[A-Z0-9]{6}\z"))
                {
                    ResponseMessage.Message = "Enter a valid 11-character IFSC code.";
                    return ResponseMessage;
                }
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                Supplier Supplier = null;
                if (model.SupplierId > 0)
                    Supplier = dataContext.Suppliers.Where(x => x.SupplierId == model.SupplierId).First();
                else
                    Supplier = new Supplier();
                Supplier.UpdatedDate = DateTime.Now;
                Supplier.CompanyName = model.CompanyName;
                Supplier.ContactPersonName = model.ContactPersonName;
                Supplier.GSTNo = model.GSTNo;
                Supplier.StateCode = model.StateCode;
                Supplier.MobileNo = model.MobileNo;
                Supplier.Email = model.Email;
                Supplier.FullAddress = model.FullAddress;
                Supplier.AccountHolderName = model.AccountHolderName;
                Supplier.BankName = model.BankName;
                Supplier.AccountNumber = model.AccountNumber;
                Supplier.IFSCCode = model.IFSCCode;
                Supplier.BranchName = model.BranchName;
                Supplier.Status = model.Status;

                if (Supplier.SupplierId == 0)
                    dataContext.Suppliers.InsertOnSubmit(Supplier);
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
        [Route("deleteSupplier")]
        public ExpandoObject DeleteSupplier(Supplier model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var Supplier = dataContext.Suppliers.Where(x => x.SupplierId == model.SupplierId).First();
                dataContext.Suppliers.DeleteOnSubmit(Supplier);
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
