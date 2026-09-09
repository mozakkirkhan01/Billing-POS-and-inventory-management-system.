using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Dynamic;
using System.Data.Common;
using Shiv;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/transferToSV")]
    public class TransferToSVController : ApiController
    {
        public class TransferToSVModel
        {
            public TransferToSV transfer { get; set; }
            public List<TransferToSVItem> transferItem { get; set; }
            public int EmployeeId { get; set; }

        }

        public class DateModel
        {
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
        }

        [HttpPost]
        [Route("TransferToSVDetailDateWise")]
        public ExpandoObject TransferToSVDetailDateWise(DateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                //var transfer = (from d1 in dataContext.TransferToSVs
                //                where (model.TransferId == d1.TransferId)
                //                select new
                //                {
                //                    d1.TransferId,
                //                    d1.TransferDate,
                //                    TransferBy = d1.TransferBy,
                //                    d1.TransferCode,
                //                    d1.Reasons,
                //                    d1.CreatedDate
                //                }).First();

                var TransferToSVDetailDateWise = (from p in dataContext.TransferToSVs
                                                  join p1 in dataContext.TransferToSVItems on p.TransferId equals p1.TransferId
                                                  join s1 in dataContext.ProductStocks on p1.ProductStockId equals s1.ProductStockId
                                                  join p2 in dataContext.Products on s1.ProductId equals p2.ProductId
                                                  join u1 in dataContext.Units on p2.UnitId equals u1.UnitId
                                                  join s2 in dataContext.Sizes on s1.SizeId equals s2.SizeId
                                                  join c1 in dataContext.Categories on p2.CategoryId equals c1.CategoryId
                                                  where (model.FromDate <= p.TransferDate || model.FromDate == null)
                                                  && (model.ToDate >= p.TransferDate || model.ToDate == null)

                                                  orderby p.TransferDate ascending
                                                  select new
                                                  {
                                                      p1.TransferItemId,
                                                      p1.Quantity,
                                                      p1.TransferId,
                                                      p1.ProductStockId,
                                                      s1.StockCode,
                                                      p2.ProductId,
                                                      p2.ProductName,
                                                      p2.DesignNo,
                                                      s2.SizeId,
                                                      s2.SizeName,
                                                      c1.CategoryName,
                                                      p2.HSNCode,
                                                      u1.UnitName,
                                                      s1.MRP,
                                                      s1.SellingPrice,
                                                      p.TransferDate,
                                                      p.TransferCode
                                                  }).ToList();

                //ResponseMessage.transfer = transfer;
                ResponseMessage.TransferToSVDetailDateWise = TransferToSVDetailDateWise;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }


        [HttpPost]
        [Route("TransferToSVDetail")]
        public ExpandoObject TransferToSVDetail(TransferToSV model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var transfer = (from d1 in dataContext.TransferToSVs
                                where (model.TransferId == d1.TransferId)
                                select new
                                {
                                    d1.TransferId,
                                    d1.TransferDate,
                                    TransferBy = d1.TransferBy,
                                    d1.TransferCode,
                                    d1.Reasons,
                                    d1.CreatedDate
                                }).First();

                var transferProductList = (from p1 in dataContext.TransferToSVItems
                                           join s1 in dataContext.ProductStocks on p1.ProductStockId equals s1.ProductStockId
                                           join p2 in dataContext.Products on s1.ProductId equals p2.ProductId
                                           join u1 in dataContext.Units on p2.UnitId equals u1.UnitId
                                           join s2 in dataContext.Sizes on s1.SizeId equals s2.SizeId
                                           join c1 in dataContext.Categories on p2.CategoryId equals c1.CategoryId
                                           where (model.TransferId == p1.TransferId)
                                           select new
                                           {
                                               p1.TransferItemId,
                                               p1.Quantity,
                                               p1.TransferId,
                                               p1.ProductStockId,
                                               s1.StockCode,
                                               p2.ProductId,
                                               p2.ProductName,
                                               p2.DesignNo,
                                               s2.SizeId,
                                               s2.SizeName,
                                               c1.CategoryName,
                                               p2.HSNCode,
                                               u1.UnitName,
                                               s1.MRP,
                                               s1.SellingPrice
                                           }).ToList();

                ResponseMessage.transfer = transfer;
                ResponseMessage.transferProductList = transferProductList;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("TransferSVList")]
        public ExpandoObject TransferSVList(TransferToSV model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.TransferToSVs
                           where (model.TransferId == d1.TransferId || model.TransferId == 0)
                           orderby d1.TransferId descending
                           select new
                           {
                               d1.TransferId,
                               d1.TransferDate,
                               TransferBy = dataContext.Employees.First(x => x.EmployeeId == d1.TransferBy).EmployeeName,
                               d1.TransferCode,
                               d1.Reasons,
                               d1.CreatedDate
                           };

                ResponseMessage.TransferSVList = list.ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("SaveTransferToSV")]
        public ExpandoObject SaveTransferToSV(TransferToSVModel model)
        {
            dynamic response = new ExpandoObject();
            ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
            DbTransaction transaction = null;
            bool IsCompleted = false;
            try
            {
                dataContext.Connection.Open();
                transaction = dataContext.Connection.BeginTransaction();
                dataContext.Transaction = transaction;
                TransferToSV Transfer = null;
                if (model.transfer.TransferId > 0)
                {
                    Transfer = dataContext.TransferToSVs.Where(x => x.TransferId == model.transfer.TransferId).First();

                }
                else
                {
                    Transfer = new TransferToSV();
                    Transfer.TransferBy = model.EmployeeId;
                    Transfer.CreatedDate = DateTime.Now;
                    Transfer.TransferCode = AppData.GenerateSTSVCode(dataContext);
                }
                Transfer.TransferDate = model.transfer.TransferDate;
                Transfer.Reasons = model.transfer.Reasons;
                Transfer.EmployeeId = model.transfer.EmployeeId;

                if (Transfer.TransferId == 0)
                    dataContext.TransferToSVs.InsertOnSubmit(Transfer);
                dataContext.SubmitChanges();

                model.transferItem.ForEach(x1 =>
                {
                    TransferToSVItem TransferItem = null;
                    if (x1.TransferItemId == 0)
                    {
                        TransferItem = new TransferToSVItem();
                    }

                    TransferItem.TransferId = Transfer.TransferId;
                    TransferItem.ProductStockId = x1.ProductStockId;
                    TransferItem.Quantity = x1.Quantity;
                    if (TransferItem.TransferItemId == 0)
                        dataContext.TransferToSVItems.InsertOnSubmit(TransferItem);
                    dataContext.SubmitChanges();


                });

                transaction.Commit();
                IsCompleted = true;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                if (!IsCompleted)
                    transaction.Rollback();
                if (ex.Message.Contains("IX"))
                    response.Message = "This Invoice no is already exist";
                else
                    response.Message = ex.Message;
            }
            finally
            {
                if (null != dataContext.Connection)
                    dataContext.Connection.Close();
            }
            return response;
        }
    }
}
