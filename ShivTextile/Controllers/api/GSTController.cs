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
    [RoutePrefix("api/GST")]
    public class GSTController : ApiController
    {
        [HttpPost]
        [Route("GSTList")]
        public ExpandoObject GSTList(GST model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.GSTs
                           where (model.GSTId == d1.GSTId || model.GSTId == 0)
                           && (model.Status == d1.Status || model.Status == 0)
                           orderby d1.GSTValue
                           select new
                           {
                               d1.GSTId,
                               d1.GSTValue,
                               d1.GSTPercent,
                               d1.Status,
                               StatusName = Enum.GetName(typeof(Status), d1.Status),
                           };

                ResponseMessage.GSTList = list.ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        //[HttpPost]
        //[Route("saveGST")]
        //public ExpandoObject SaveGST(GST model)
        //{
        //    dynamic ResponseMessage = new ExpandoObject();
        //    try
        //    {
        //        ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
        //        GST GST = null;
        //        if (model.GSTId > 0)
        //            GST = dataContext.GSTs.Where(x => x.GSTId == model.GSTId).First();
        //        else
        //            GST = new GST();
        //        GST.GSTPercent = model.GSTPercent;
        //        GST.GSTValue = model.GSTValue;
        //        GST.Status = model.Status;

        //        if (GST.GSTId == 0)
        //            dataContext.GSTs.InsertOnSubmit(GST);
        //        dataContext.SubmitChanges();
        //        ResponseMessage.Message = ConstantData.SuccessMessage;
        //    }
        //    catch (Exception ex)
        //    {
        //        if (ex.Message.Contains("IX"))
        //            ResponseMessage.Message = "This record is already exist";
        //        else
        //            ResponseMessage.Message = ex.Message;
        //    }
        //    return ResponseMessage;
        //}

        //[HttpPost]
        //[Route("deleteGST")]
        //public ExpandoObject DeleteGST(GST model)
        //{
        //    dynamic ResponseMessage = new ExpandoObject();
        //    try
        //    {
        //        ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
        //        var GST = dataContext.GSTs.Where(x => x.GSTId == model.GSTId).First();
        //        dataContext.GSTs.DeleteOnSubmit(GST);
        //        dataContext.SubmitChanges();
        //        ResponseMessage.Message = ConstantData.SuccessMessage;
        //    }
        //    catch (Exception ex)
        //    {
        //        if (ex.Message.Contains("FK"))
        //            ResponseMessage.Message = "This record is in use.so can't delete.";
        //        else
        //            ResponseMessage.Message = ex.Message;
        //    }
        //    return ResponseMessage;
        //}
    }
}
