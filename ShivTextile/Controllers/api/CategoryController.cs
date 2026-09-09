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
    [RoutePrefix("api/Category")]
    public class CategoryController : ApiController
    {
        [HttpPost]
        [Route("CategoryList")]
        public ExpandoObject CategoryList(Category model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.Categories
                           where (model.CategoryId == d1.CategoryId || model.CategoryId == 0)
                           && (model.Status == d1.Status || model.Status == 0)
                           orderby d1.CategoryName
                           select new
                           {
                               d1.CategoryId,
                               d1.CategoryName,
                               d1.ItemType,
                               ItemTypeName = d1.ItemType == 1 ? "Stitch" : d1.ItemType == 2 ? "UnStitch" : "",
                               d1.Status,
                               StatusName = Enum.GetName(typeof(Status), d1.Status),
                               d1.UpdatedDate,
                           };

                ResponseMessage.CategoryList = list.ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("saveCategory")]
        public ExpandoObject SaveCategory(Category model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                Category Category = null;
                if (model.CategoryId > 0)
                    Category = dataContext.Categories.Where(x => x.CategoryId == model.CategoryId).First();
                else
                    Category = new Category();
                Category.UpdatedDate = DateTime.Now;
                Category.ItemType = model.ItemType;
                Category.CategoryName = model.CategoryName;
                Category.Status = model.Status;

                if (Category.CategoryId == 0)
                    dataContext.Categories.InsertOnSubmit(Category);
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
        [Route("deleteCategory")]
        public ExpandoObject DeleteCategory(Category model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var Category = dataContext.Categories.Where(x => x.CategoryId == model.CategoryId).First();
                dataContext.Categories.DeleteOnSubmit(Category);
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
