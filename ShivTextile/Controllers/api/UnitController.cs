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
    [RoutePrefix("api/Unit")]
    public class UnitController : ApiController
    {
        [HttpPost]
        [Route("UnitList")]
        public ExpandoObject UnitList(Unit model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.Units
                           join d2 in dataContext.Units on d1.UnitParentId equals d2.UnitId into subParentUnit
                           where (model.UnitId == d1.UnitId || model.UnitId == 0)
                           && (model.Status == d1.Status || model.Status == 0)
                           && (model.UnitParentId == d1.UnitParentId || model.UnitParentId == 0)
                           orderby d1.UnitParentId, d1.UnitName
                           select new
                           {
                               d1.UnitId,
                               d1.UnitName,
                               d1.UnitParentId,
                               ParentUnitName = subParentUnit.Any() ? subParentUnit.First().UnitName : "",
                               d1.Status,
                               StatusName = Enum.GetName(typeof(Status), d1.Status),
                               d1.UpdatedDate,
                           };

                ResponseMessage.UnitList = list.ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("saveUnit")]
        public ExpandoObject SaveUnit(Unit model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                Unit Unit = null;
                if (model.UnitId > 0)
                    Unit = dataContext.Units.Where(x => x.UnitId == model.UnitId).First();
                else
                    Unit = new Unit();
                Unit.UpdatedDate = DateTime.Now;
                Unit.UnitName = model.UnitName;
                Unit.UnitParentId = model.UnitParentId;
                Unit.Status = model.Status;

                if (Unit.UnitId == 0)
                    dataContext.Units.InsertOnSubmit(Unit);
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
        [Route("deleteUnit")]
        public ExpandoObject DeleteUnit(Unit model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var Unit = dataContext.Units.Where(x => x.UnitId == model.UnitId).First();
                dataContext.Units.DeleteOnSubmit(Unit);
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
