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
    [RoutePrefix("api/Head")]
    public class HeadController : ApiController
    {
        [HttpPost]
        [Route("HeadList")]
        public ExpandoObject HeadList(Head model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.Heads
                           where (model.HeadId == d1.HeadId || model.HeadId == 0)
                           && (model.Status == d1.Status || model.Status == 0)
                           orderby d1.HeadName
                           select new
                           {
                               d1.HeadId,
                               d1.HeadName,
                               d1.Status,
                               StatusName = Enum.GetName(typeof(Status), d1.Status),
                           };

                ResponseMessage.HeadList = list.ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("saveHead")]
        public ExpandoObject SaveHead(Head model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                Head Head = null;
                if (model.HeadId > 0)
                    Head = dataContext.Heads.Where(x => x.HeadId == model.HeadId).First();
                else
                    Head = new Head();
                Head.HeadName = model.HeadName;
                Head.Status = model.Status;

                if (Head.HeadId == 0)
                    dataContext.Heads.InsertOnSubmit(Head);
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
        [Route("deleteHead")]
        public ExpandoObject DeleteHead(Head model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var Head = dataContext.Heads.Where(x => x.HeadId == model.HeadId).First();
                dataContext.Heads.DeleteOnSubmit(Head);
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
