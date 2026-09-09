using Shiv;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/Employee")]
    public class EmployeeController : ApiController
    {
        [HttpPost]
        [Route("EmployeeList")]
        public ExpandoObject EmployeeList(Employee model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
             {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.Employees
                           where (model.EmployeeId == d1.EmployeeId || model.EmployeeId == 0)
                           &&(model.ShopId == d1.ShopId || model.ShopId == null )
                           && (model.Status == d1.Status || model.Status == 0)
                           orderby d1.EmployeeId descending
                           select new
                           {
                               d1.EmployeeId,
                               d1.UserName,
                               d1.EmployeeType,
                               EmployeeTypeName = Enum.GetName(typeof(EmployeeType), d1.EmployeeType),
                               d1.EmployeeCode,
                               d1.IsSuperAdmin,
                               d1.EmployeeName,
                               d1.MobileNo,
                               d1.AlternateNo,
                               d1.Email,
                               d1.FullAddress,
                               d1.Shop.Address,
                               d1.Status,
                               d1.ShopId,
                               d1.Shop.ShopName,
                               StatusName = Enum.GetName(typeof(Status), d1.Status),
                               d1.JoinDate,
                               d1.EmployeePhoto,
                           };

                ResponseMessage.EmployeeList = list.OrderBy(x=>x.EmployeeName).ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("saveEmployee")]
        public ExpandoObject SaveEmployee(Employee model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                Employee Employee = null;
                if (model.EmployeeId > 0)
                    Employee = dataContext.Employees.Where(x => x.EmployeeId == model.EmployeeId).First();
                else
                    Employee = new Employee();
                Employee.UserName = model.UserName;
                Employee.EmployeeType = model.EmployeeType;
                Employee.IsSuperAdmin = model.IsSuperAdmin;
                Employee.EmployeeName = model.EmployeeName;
                Employee.AlternateNo = model.AlternateNo;
                Employee.JoinDate = DateTime.Now;
                Employee.MobileNo = model.MobileNo;
                Employee.Email = model.Email;
                Employee.FullAddress = model.FullAddress;
                Employee.LoginPassword = model.LoginPassword != null ? CryptoEngine.Encrypt(model.LoginPassword) : null;
                Employee.Status = model.Status;
                Employee.ShopId = model.ShopId;

                if (Employee.EmployeeId == 0)
                {
                    Employee.EmployeeCode = AppData.GenerateEmployeeCode(dataContext);
                    dataContext.Employees.InsertOnSubmit(Employee);
                }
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
        [Route("deleteEmployee")]
        public ExpandoObject DeleteEmployee(Employee model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var Employee = dataContext.Employees.Where(x => x.EmployeeId == model.EmployeeId).First();
                dataContext.Employees.DeleteOnSubmit(Employee);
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

        [HttpPost]
        [Route("changePassword")]
        public ExpandoObject changePassword(ChangePasswordModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                Employee Employee = dataContext.Employees.Where(x => x.EmployeeId == model.Id).First();
                if (CryptoEngine.Encrypt(model.CurrentPassword) != Employee.LoginPassword)
                    throw new Exception("Invalid Current password!!");
                Employee.LoginPassword = CryptoEngine.Encrypt(model.NewPassword);
                dataContext.SubmitChanges();

                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("EmployeeLogin")]
        public ExpandoObject EmployeeLogin(Employee model)
        {
            dynamic response = new ExpandoObject();
            ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
            LoginLog loginLog = new LoginLog();
            try
            {
                loginLog.IPAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
                if (HttpContext.Current.Request.Browser.IsMobileDevice)
                    loginLog.LoginDevice = "Mobile";
                else
                    loginLog.LoginDevice = "Computer";
                if (HttpContext.Current.Request.UrlReferrer != null)
                    loginLog.ReferrerUrl = HttpContext.Current.Request.UrlReferrer.ToString();
                else
                    loginLog.ReferrerUrl = "";


                HttpBrowserCapabilities bcr = HttpContext.Current.Request.Browser;
                loginLog.UserName = model.UserName;
                loginLog.LoginPassword = (model.LoginPassword);
                //loginLog.LoginPassword = Password;

                loginLog.ClientBrowser = bcr.Browser;
                loginLog.LoginTime = DateTime.Now;
                loginLog.LastUpdatedOn = DateTime.Now;
                loginLog.LoginResult = (byte)LoginResult.Error;

                int countEmployee = (from e1 in dataContext.Employees
                                     where (e1.UserName == model.UserName)
                                     select e1).Count();
                if (countEmployee <= 0)
                {
                    loginLog.LoginResult = (byte)LoginResult.WrongUserName;
                    throw new Exception("Invalid User Id or Password");
                }
                var employeeLogin = (from e1 in dataContext.Employees
                                     where (e1.UserName == model.UserName)
                                     select e1).First();

                if (employeeLogin.Status == (byte)Status.Inactive)
                {
                    loginLog.LoginResult = (byte)LoginResult.AccountNotActive;
                    throw new Exception("Invalid User Id or Password");
                }
                if (employeeLogin.LoginPassword != (CryptoEngine.Encrypt(model.LoginPassword)))
                {
                    loginLog.LoginResult = (byte)LoginResult.WrongPassword;
                    throw new Exception("Invalid User Id or Password");
                }

                loginLog.LoginResult = (byte)LoginResult.Successful;

                response.UserDetail = (from e1 in dataContext.Employees
                                       where e1.EmployeeId == employeeLogin.EmployeeId
                                       select new
                                       {
                                           e1.EmployeeId,
                                           e1.EmployeeName,
                                           e1.UserName,
                                           e1.FullAddress,
                                           e1.EmployeeCode,
                                           e1.MobileNo,
                                           e1.AlternateNo,
                                           e1.Email,
                                           e1.EmployeePhoto,
                                           e1.EmployeeType,
                                           e1.ShopId,
                                           EmployeeTypeName = Enum.GetName(typeof(EmployeeType), e1.EmployeeType),
                                       }).First();
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                dataContext.LoginLogs.InsertOnSubmit(loginLog);
                dataContext.SubmitChanges();
                response.Message = ex.Message;
            }
            return response;
        }

        public class ChangePasswordModel
        {
            public string CurrentPassword { get; set; }
            public string NewPassword { get; set; }
            public int Id { get; set; }
        }
    }
}
