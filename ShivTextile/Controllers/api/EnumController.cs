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
    [RoutePrefix("api/enum")]
    public class EnumController : ApiController
    {
        public class StatusModel
        {
            public byte Key { get; set; }
            public string Value { get; set; }
        }

        [HttpGet]
        [Route("ItemTypeList")]
        public ExpandoObject ItemTypeList()
        {
            dynamic response = new ExpandoObject();
            try
            {
                var list = new List<StatusModel>();
                var data = Enum.GetValues(typeof(ItemType)).Cast<ItemType>().Select(x => (byte)x).ToList();
                data.ForEach(x => list.Add(new StatusModel { Key = x, Value = System.Text.RegularExpressions.Regex.Replace(Enum.GetName(typeof(ItemType), x), "[A-Z]", "$0") }));
                response.ItemTypeList = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpGet]
        [Route("PaymentStatusList")]
        public ExpandoObject PaymentStatusList()
        {
            dynamic response = new ExpandoObject();
            try
            {
                var list = new List<StatusModel>();
                var data = Enum.GetValues(typeof(PaymentStatus)).Cast<PaymentStatus>().Select(x => (byte)x).ToList();
                data.ForEach(x => list.Add(new StatusModel { Key = x, Value = System.Text.RegularExpressions.Regex.Replace(Enum.GetName(typeof(PaymentStatus), x), "[A-Z]", "$0") }));
                response.PaymentStatusList = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch(Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpGet]
        [Route("PaymentModeList")]
        public ExpandoObject PaymentModeList()
        {
            dynamic response = new ExpandoObject();
            try
            {
                var list = new List<StatusModel>();
                var data = Enum.GetValues(typeof(PaymentMode)).Cast<PaymentMode>().Select(x => (byte)x).ToList();
                data.ForEach(x => list.Add(new StatusModel { Key = x, Value = System.Text.RegularExpressions.Regex.Replace(Enum.GetName(typeof(PaymentMode), x), "[A-Z]", "$0") }));
                response.PaymentModeList = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch(Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }
        [HttpGet]
        [Route("EmployeeTypeList")]
        public ExpandoObject EmployeeTypeList()
        {
            dynamic Response = new ExpandoObject();
            try
            {
                var list = new List<StatusModel>();
                var data = Enum.GetValues(typeof(EmployeeType)).Cast<EmployeeType>().Select(x => (byte)x).ToList();
                data.ForEach(x => list.Add(new StatusModel { Key = x, Value = System.Text.RegularExpressions.Regex.Replace(Enum.GetName(typeof(EmployeeType), x), "[A-Z]", " $0")  }));
                Response.EmployeeTypeList = list;
                Response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                Response.Message = ex.Message;
            }
            return Response;
        }
        [HttpGet]
        [Route("PartyTypeList")]
        public ExpandoObject PartyTypeList()
        {
            dynamic Response = new ExpandoObject();
            try
            {
                var list = new List<StatusModel>();
                var data = Enum.GetValues(typeof(PartyType)).Cast<PartyType>().Select(x => (byte)x).ToList();
                data.ForEach(x => list.Add(new StatusModel { Key = x, Value = System.Text.RegularExpressions.Regex.Replace(Enum.GetName(typeof(PartyType), x), "[A-Z]", " $0")  }));
                Response.PartyTypeList = list;
                Response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                Response.Message = ex.Message;
            }
            return Response;
        }
    }
}
