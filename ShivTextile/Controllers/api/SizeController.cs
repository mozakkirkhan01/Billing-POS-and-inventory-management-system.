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
    [RoutePrefix("api/Size")]
    public class SizeController : ApiController
    {
        [HttpPost]
        [Route("SizeList")]
        public ExpandoObject SizeList(Size model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.Sizes
                           where (model.SizeId == d1.SizeId || model.SizeId == 0)
                           && (model.Status == d1.Status || model.Status == 0)
                           orderby d1.SizeName
                           select new
                           {
                               d1.SizeId,
                               d1.SizeName,
                               d1.Status,
                               StatusName = Enum.GetName(typeof(Status), d1.Status),
                               d1.UpdatedDate,
                           };

                ResponseMessage.SizeList = list.ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("saveSize")]
        public ExpandoObject SaveSize(Size model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                Size Size = null;
                if (model.SizeId > 0)
                    Size = dataContext.Sizes.Where(x => x.SizeId == model.SizeId).First();
                else
                    Size = new Size();
                Size.UpdatedDate = DateTime.Now;
                Size.SizeName = model.SizeName;
                Size.Status = model.Status;

                if (Size.SizeId == 0)
                    dataContext.Sizes.InsertOnSubmit(Size);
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
        [Route("deleteSize")]
        public ExpandoObject DeleteSize(Size model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var Size = dataContext.Sizes.Where(x => x.SizeId == model.SizeId).First();
                dataContext.Sizes.DeleteOnSubmit(Size);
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
