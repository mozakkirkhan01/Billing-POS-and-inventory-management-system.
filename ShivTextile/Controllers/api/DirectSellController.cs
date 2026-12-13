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
    [RoutePrefix("api/directSell")]
    public class DirectSellController : ApiController
    {

        public class SellDateModel
        {
            public DirectSell Sell { get; set; }
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public int DirectSellId { get; set; }
            public int EmployeeId { get; set; }
            public int? ShopId { get; set; }
        }

        public class summaryModel
        {
            public string SellsName { get; set; }
            public decimal TotalSaleAmount { get; set; }
            public decimal TotalSales { get; set; }
            public decimal TotalSaleItem { get; set; }
        }

        [HttpPost]
        [Route("DirectSaleBillerReport")]
        public ExpandoObject DirectSaleBillerReport(SellDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

                var list = (from d1 in dataContext.DirectSells
                                //join s1 in dataContext.Shops on d1.ShopId equals s1.ShopId
                                //join s1 in dataContext.Customers on d1.CustomerId equals s1.CustomerId
                            where (model.FromDate.Value.Date <= d1.InvoiceDate.Date)
                            && (model.ToDate.Value.Date >= d1.InvoiceDate.Date)
                            && (model.EmployeeId == d1.CreatedBy || model.EmployeeId == 0)
                            orderby d1.DirectSellId descending
                            select new
                            {
                                d1.DirectSellId,
                                d1.InvoiceDate,
                                d1.InvoiceNo,
                                d1.DuesAmount,
                                d1.CustomerName,
                                d1.MobileNo,
                                d1.DiscountAmount,
                                d1.TotalAmount,
                                d1.TaxableAmount,
                                d1.CGSTAmount,
                                d1.SGSTAmount,
                                d1.IGSTAmount,
                                NetAmount = Math.Round((d1.NetAmount), MidpointRounding.AwayFromZero),
                                //d1.NetAmount,
                                d1.RoundOff,
                                d1.GrandTotal,
                                d1.SellStatus,
                                d1.EmployeeId,
                                d1.CreatedBy,
                                CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).FirstOrDefault().EmployeeName,
                                SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).FirstOrDefault().EmployeeName,
                                //d1.ShopId,
                                //s1.ShopName
                            }).ToList();
                List<summaryModel> summaries = new List<summaryModel>();

                foreach (var data in list.GroupBy(x => x.CreatedBy))
                {
                    summaryModel summaryModel = new summaryModel();
                    summaryModel.SellsName = data.FirstOrDefault().CreatedName;
                    summaryModel.TotalSaleAmount = data.Where(x => x.CreatedBy == data.Key).Sum(y => y.GrandTotal);
                    summaryModel.TotalSales = data.Where(x => x.CreatedBy == data.Key).Count();
                    summaries.Add(summaryModel);
                }

                ResponseMessage.DirectSaleBillerReport = summaries;

                //var list = from d1 in dataContext.DirectSells
                //           where (model.FromDate.Date <= d1.InvoiceDate.Date)
                //           && (model.ToDate.Date >= d1.InvoiceDate.Date)
                //           && (model.EmployeeId == d1.CreatedBy)
                //           select d1;
                //summaryModel summaryModel = new summaryModel();
                //summaryModel.SellsName = list.First().Employee2.EmployeeName;
                //summaryModel.TotalSaleAmount = list.Sum(x => x.GrandTotal);
                //summaryModel.TotalSales = list.Count();

                //ResponseMessage.DirectSaleBillerReport = summaryModel;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("DirectSaleSummaryReport")]
        public ExpandoObject DirectSaleSummaryReport(SellDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

                var list = (from d1 in dataContext.DirectSells
                                //join s1 in dataContext.Shops on d1.ShopId equals s1.ShopId
                                //join s1 in dataContext.Customers on d1.CustomerId equals s1.CustomerId
                            where (model.FromDate.Value.Date <= d1.InvoiceDate.Date)
                            && (model.ToDate.Value.Date >= d1.InvoiceDate.Date)
                            && (model.EmployeeId == d1.EmployeeId || model.EmployeeId == 0)
                            orderby d1.DirectSellId descending
                            select new
                            {
                                d1.DirectSellId,
                                d1.InvoiceDate,
                                d1.DuesAmount,
                                d1.InvoiceNo,
                                d1.CustomerName,
                                d1.MobileNo,
                                d1.DiscountAmount,
                                d1.TotalAmount,
                                d1.TaxableAmount,
                                d1.CGSTAmount,
                                d1.SGSTAmount,
                                d1.IGSTAmount,
                                NetAmount = Math.Round((d1.NetAmount), MidpointRounding.AwayFromZero),
                                //d1.NetAmount,
                                d1.RoundOff,
                                d1.GrandTotal,
                                d1.SellStatus,
                                d1.EmployeeId,
                                CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).FirstOrDefault().EmployeeName,
                                SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).FirstOrDefault().EmployeeName,
                                //d1.ShopId,
                                //s1.ShopName
                            }).ToList();
                List<summaryModel> summaries = new List<summaryModel>();

                foreach (var data in list.GroupBy(x => x.EmployeeId))
                {
                    summaryModel summaryModel = new summaryModel();
                    summaryModel.SellsName = data.FirstOrDefault().SellsName;
                    summaryModel.TotalSaleAmount = data.Where(x => x.EmployeeId == data.Key).Sum(y => y.GrandTotal);
                    summaryModel.TotalSales = data.Where(x => x.EmployeeId == data.Key).Count();
                    summaries.Add(summaryModel);
                }

                ResponseMessage.DirectSaleSummaryReport = summaries;

                //var list = from d1 in dataContext.DirectSells
                //           where (model.FromDate.Date <= d1.InvoiceDate.Date)
                //           && (model.ToDate.Date >= d1.InvoiceDate.Date)
                //           && (model.EmployeeId == d1.EmployeeId)
                //           select d1;
                //summaryModel summaryModel = new summaryModel();
                //summaryModel.SellsName = list.First().Employee2.EmployeeName;
                //summaryModel.TotalSaleAmount = list.Sum(x => x.GrandTotal);
                //summaryModel.TotalSales = list.Count();

                //ResponseMessage.DirectSaleSummaryReport = summaryModel;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("DailyDirectSellList")]
        public ExpandoObject DailyDirectSellList(SellDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = (from d1 in dataContext.DirectSells
                            where (model.FromDate.Value.Date <= d1.InvoiceDate.Date)
                            && (model.ToDate.Value.Date >= d1.InvoiceDate.Date)
                            && (model.EmployeeId == d1.EmployeeId || model.EmployeeId == 0)
                            && (model.ShopId == dataContext.Employees.First(e => e.EmployeeId == d1.CreatedBy).ShopId || model.ShopId == 0)
                            orderby d1.DirectSellId descending
                            select new
                            {
                                d1.DirectSellId,
                                d1.InvoiceDate,
                                d1.InvoiceNo,
                                d1.DuesAmount,
                                d1.CustomerName,
                                d1.MobileNo,
                                d1.DiscountAmount,
                                d1.TotalAmount,
                                d1.TaxableAmount,
                                d1.CGSTAmount,
                                d1.SGSTAmount,
                                d1.IGSTAmount,
                                NetAmount = Math.Round((d1.NetAmount), MidpointRounding.AwayFromZero),
                                //d1.NetAmount,
                                d1.RoundOff,
                                d1.GrandTotal,
                                d1.SellStatus,
                                d1.EmployeeId,
                                CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).FirstOrDefault().EmployeeName,
                                SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).FirstOrDefault().EmployeeName,
                                //d1.ShopId,
                                //s1.ShopName
                            }).ToList();
                List<summaryModel> summaries = new List<summaryModel>();

                foreach (var data in list.GroupBy(x => x.EmployeeId))
                {
                    summaryModel summaryModel = new summaryModel();
                    summaryModel.SellsName = dataContext.Employees.Where(x => x.EmployeeId == data.Key).FirstOrDefault().EmployeeName;
                    summaryModel.TotalSaleAmount = dataContext.DirectSells.Where(x => x.EmployeeId == data.Key).Sum(y => y.GrandTotal);
                    summaryModel.TotalSales = dataContext.DirectSells.Where(x => x.EmployeeId == data.Key).Count();
                    summaries.Add(summaryModel);
                }

                ResponseMessage.summaries = summaries;
                ResponseMessage.DailyDirectSellList = list.ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("DirectBillDetailForReturn")]
        public ExpandoObject DirectBillDetailForReturn(DirectSell model)
        {
            dynamic response = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

                var list = (from p1 in dataContext.DirectSellProducts
                            join s2 in dataContext.DirectSells on p1.DirectSellId equals s2.DirectSellId
                            where (model.InvoiceNo == s2.InvoiceNo)
                            select new
                            {
                                p1.DirectSellProductId,
                                p1.DirectSellId,
                                p1.ProductName,
                                p1.SellingPrice,
                                p1.Quantity,
                                p1.BasicAmount,
                                p1.DiscountPercentage,
                                p1.DiscountAmount,
                                p1.TaxableAmount,
                                p1.GSTPercentage,
                                p1.CGSTAmount,
                                p1.SGSTAmount,
                                p1.IGSTAmount,
                                p1.GrossAmount,
                                p1.UpdatedDate,
                                p1.SellingStatus,
                                s2.InvoiceNo,
                                s2.CustomerName,
                                s2.DuesAmount,
                                CreatedName = dataContext.Employees.Where(x => x.EmployeeId == s2.CreatedBy).First().EmployeeName,
                                SellsName = dataContext.Employees.Where(x => x.EmployeeId == s2.EmployeeId).First().EmployeeName,
                            }).ToList();

                response.DirectBillDetailForReturnList = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("DirectBillDetail")]
        public ExpandoObject DirectBillDetail(DirectSell model)
        {
            dynamic response = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

                var list = (from p1 in dataContext.DirectSellProducts
                            join s2 in dataContext.DirectSells on p1.DirectSellId equals s2.DirectSellId
                            where (model.DirectSellId == s2.DirectSellId)
                            select new
                            {
                                p1.DirectSellProductId,
                                p1.DirectSellId,
                                p1.ProductName,
                                p1.SellingPrice,
                                p1.Quantity,
                                p1.BasicAmount,
                                p1.DiscountPercentage,
                                p1.DiscountAmount,
                                p1.TaxableAmount,
                                p1.GSTPercentage,
                                p1.CGSTAmount,
                                p1.SGSTAmount,
                                p1.IGSTAmount,
                                p1.GrossAmount,
                                p1.UpdatedDate,
                                p1.SellingStatus,
                                s2.InvoiceNo,
                                s2.CustomerName,
                                s2.DuesAmount,
                                CreatedName = dataContext.Employees.Where(x => x.EmployeeId == s2.CreatedBy).First().EmployeeName,
                                SellsName = dataContext.Employees.Where(x => x.EmployeeId == s2.EmployeeId).First().EmployeeName,
                            }).ToList();

                response.DirectBillDetailList = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }
        public class SaveSellModel
        {
            public DirectSell Sell { get; set; }
            public List<DirectSellProduct> SellProductList { get; set; }
            public int EmployeeId { get; set; }

        }

        [HttpPost]
        [Route("DirectSellDetail")]
        public ExpandoObject DirectSellDetail(DirectSell model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var DirectSell = (from d1 in dataContext.DirectSells
                                      //join s1 in dataContext.Customers on d1.CustomerId equals s1.CustomerId
                                  where (model.DirectSellId == d1.DirectSellId)
                                  select new
                                  {
                                      d1.DirectSellId,
                                      d1.InvoiceDate,
                                      d1.InvoiceNo,
                                      d1.CustomerName,
                                      d1.MobileNo,
                                      d1.DiscountAmount,
                                      d1.TotalAmount,
                                      d1.TaxableAmount,
                                      d1.CGSTAmount,
                                      d1.SGSTAmount,
                                      d1.IGSTAmount,
                                      d1.NetAmount,
                                      d1.RoundOff,
                                      d1.GrandTotal,
                                      d1.SellStatus,
                                      d1.DuesAmount,
                                      d1.Employee.EmployeeName,
                                  }).First();

                var DirectSellProductList = (from p1 in dataContext.DirectSellProducts
                                                 //join s1 in dataContext.ProductStocks on p1.ProductStockId equals s1.ProductStockId
                                                 //join p2 in dataContext.Products on s1.ProductId equals p2.ProductId
                                                 //join u1 in dataContext.Units on p2.UnitId equals u1.UnitId
                                                 //join s2 in dataContext.Sizes on s1.SizeId equals s2.SizeId
                                             where (model.DirectSellId == p1.DirectSellId)
                                             select new
                                             {
                                                 p1.DirectSellProductId,
                                                 p1.DirectSellId,
                                                 //p1.ProductStockId,
                                                 //s1.StockCode,
                                                 //s1.ProductId,
                                                 p1.ProductName,
                                                 //s1.SizeId,
                                                 //s2.SizeName,
                                                 //p2.HSNCode,
                                                 //u1.UnitName,
                                                 //p1.MRP,
                                                 p1.SellingPrice,
                                                 p1.Quantity,
                                                 //AvailableQuantity = s1.Quantity + p1.Quantity,
                                                 p1.BasicAmount,
                                                 p1.DiscountPercentage,
                                                 p1.DiscountAmount,
                                                 p1.TaxableAmount,
                                                 p1.GSTPercentage,
                                                 p1.CGSTAmount,
                                                 p1.SGSTAmount,
                                                 p1.IGSTAmount,
                                                 p1.GrossAmount,
                                                 p1.UpdatedDate,
                                                 p1.SellingStatus,
                                                 p1.Employee.EmployeeName
                                             }).ToList();

                ResponseMessage.DirectSell = DirectSell;
                ResponseMessage.DirectSellProductList = DirectSellProductList;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }


        [HttpPost]
        [Route("DirectSellList")]
        public ExpandoObject DirectSellList(SellDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = (from d1 in dataContext.DirectSells
                            where (model.DirectSellId == d1.DirectSellId || model.DirectSellId == 0)
                            && (model.FromDate <= d1.InvoiceDate.Date || model.FromDate == null)
                            && (model.ToDate >= d1.InvoiceDate.Date || model.ToDate == null)
                            && (model.ShopId == dataContext.Employees.First(e => e.EmployeeId == d1.CreatedBy).ShopId || model.ShopId == null)
                            orderby d1.DirectSellId descending
                            select new
                            {
                                d1.DirectSellId,
                                d1.InvoiceDate,
                                d1.InvoiceNo,
                                d1.CustomerName,
                                d1.MobileNo,
                                d1.DiscountAmount,
                                d1.TotalAmount,
                                d1.TaxableAmount,
                                d1.CGSTAmount,
                                d1.SGSTAmount,
                                d1.IGSTAmount,
                                d1.NetAmount,
                                d1.RoundOff,
                                d1.GrandTotal,
                                d1.SellStatus,
                                d1.DuesAmount,
                            }).ToList();

                IEnumerable<List<T>> SplitList<T>(List<T> items, int size = 1000)
                {
                    for (int i = 0; i < items.Count; i += size)
                        yield return items.GetRange(i, Math.Min(size, items.Count - i));
                }

                var directSellIds = list.Select(x => x.DirectSellId).Distinct().ToList();
                var oldSellIds = new HashSet<int>();
                var newReturnTotals = new Dictionary<int, decimal>();

                foreach (var batch in SplitList(directSellIds))
                {
                    var batchOldIds = dataContext.ReturnDirectSells
                        .Where(rp => batch.Contains(rp.DirectSellId))
                        .Select(rp => rp.DirectSellId)
                        .Distinct()
                        .ToList();
                    foreach (var id in batchOldIds)
                        oldSellIds.Add(id);
                }

                foreach (var batch in SplitList(directSellIds))
                {
                    var batchNewTotals = dataContext.ReturnDirectSells
                        .Where(rp => rp.NewDirectSellId.HasValue && batch.Contains(rp.NewDirectSellId.Value))
                        .GroupBy(rp => rp.NewDirectSellId.Value)
                        .Select(g => new { DirectSellId = g.Key, ReturnTotal = g.Sum(x => x.GrossAmount) })
                        .ToList();
                    foreach (var item in batchNewTotals)
                    {
                        decimal existing;
                        newReturnTotals[item.DirectSellId] = (newReturnTotals.TryGetValue(item.DirectSellId, out existing) ? existing : 0m) + item.ReturnTotal;
                    }
                }

                var result = list.Select(d1 =>
                {
                    decimal returnAmtForNew;
                    bool hasNewReturn = newReturnTotals.TryGetValue(d1.DirectSellId, out returnAmtForNew);
                    bool isOldReturn = oldSellIds.Contains(d1.DirectSellId);
                    int oldSellId = isOldReturn ? d1.DirectSellId : 0;
                    int newSellId = hasNewReturn ? d1.DirectSellId : 0;
                    string statusName = isOldReturn ? "Return" : (hasNewReturn ? "New" : "Normal");
                    decimal netPayable = Math.Round(d1.GrandTotal - (hasNewReturn ? returnAmtForNew : 0m), 2);

                    return new
                    {
                        d1.DirectSellId,
                        d1.InvoiceDate,
                        d1.InvoiceNo,
                        d1.CustomerName,
                        d1.MobileNo,
                        d1.DiscountAmount,
                        d1.TotalAmount,
                        d1.TaxableAmount,
                        d1.CGSTAmount,
                        d1.SGSTAmount,
                        d1.IGSTAmount,
                        d1.NetAmount,
                        d1.RoundOff,
                        d1.GrandTotal,
                        d1.SellStatus,
                        d1.DuesAmount,
                        OldDirectSellId = oldSellId,
                        NewDirectSellId = newSellId,
                        StatusName = statusName,
                        ReturnAmount = hasNewReturn ? Math.Round(returnAmtForNew, 2) : 0m,
                        NetPayableAmount = netPayable,
                    };
                }).ToList();

                ResponseMessage.DirectSellList = result;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("SaveDirectSell")]
        public ExpandoObject SaveDirectSell(SaveSellModel model)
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
                DirectSell Sell = null;
                if (model.Sell.DirectSellId > 0)
                {
                    Sell = dataContext.DirectSells.Where(x => x.DirectSellId == model.Sell.DirectSellId).First();

                    Sell.UpdatedBy = model.EmployeeId;
                    Sell.UpdatedDate = DateTime.Now;
                }
                else
                {
                    Sell = new DirectSell();
                    Sell.CreatedBy = model.EmployeeId;
                    Sell.CreatedDate = DateTime.Now;
                    Sell.InvoiceNo = AppData.GenerateInvoiceCode2(dataContext);
                }
                Sell.InvoiceDate = model.Sell.InvoiceDate;
                Sell.CustomerName = model.Sell.CustomerName;
                Sell.MobileNo = model.Sell.MobileNo;
                Sell.GstNo = model.Sell.GstNo;
                Sell.TotalAmount = model.Sell.TotalAmount;
                Sell.DiscountAmount = model.Sell.DiscountAmount;
                Sell.TaxableAmount = model.Sell.TaxableAmount;
                Sell.CGSTAmount = model.Sell.CGSTAmount;
                Sell.SGSTAmount = model.Sell.SGSTAmount;
                Sell.IGSTAmount = model.Sell.IGSTAmount;
                Sell.NetAmount = model.Sell.NetAmount;
                Sell.RoundOff = model.Sell.RoundOff;
                Sell.GrandTotal = model.Sell.GrandTotal;
                Sell.DuesAmount = model.Sell.DuesAmount;
                Sell.SellStatus = model.Sell.SellStatus;
                Sell.EmployeeId = model.Sell.EmployeeId;

                if (Sell.DirectSellId == 0)
                    dataContext.DirectSells.InsertOnSubmit(Sell);
                dataContext.SubmitChanges();

                model.SellProductList.ForEach(x1 =>
                {
                    decimal newStockQuantity = x1.Quantity;
                    DirectSellProduct SellProduct = null;
                    if (x1.DirectSellProductId == 0)
                    {
                        SellProduct = new DirectSellProduct();
                    }
                    else
                    {
                        SellProduct = dataContext.DirectSellProducts.First(x => x.DirectSellProductId == x1.DirectSellProductId);
                        if (SellProduct.Quantity != x1.Quantity)
                            newStockQuantity = x1.Quantity - SellProduct.Quantity;
                    }
                    SellProduct.DirectSellId = Sell.DirectSellId;
                    SellProduct.ProductName = x1.ProductName;
                    SellProduct.SellingPrice = x1.SellingPrice;
                    SellProduct.DiscountPercentage = x1.DiscountPercentage;
                    SellProduct.DiscountAmount = x1.DiscountAmount;
                    SellProduct.BasicAmount = x1.BasicAmount;
                    SellProduct.Quantity = x1.Quantity;
                    SellProduct.TaxableAmount = x1.TaxableAmount;
                    SellProduct.GSTPercentage = x1.GSTPercentage;
                    SellProduct.CGSTAmount = x1.CGSTAmount;
                    SellProduct.SGSTAmount = x1.SGSTAmount;
                    SellProduct.IGSTAmount = x1.IGSTAmount;
                    SellProduct.GrossAmount = x1.GrossAmount;
                    SellProduct.UpdatedBy = model.EmployeeId;
                    SellProduct.UpdatedDate = DateTime.Now;
                    SellProduct.SellingStatus = 1;

                    // *** NEW: Save the EmployeeId for each product ***
                    if (x1.EmployeeId == null)
                    {
                        throw new Exception("EmployeeId cannot be null");
                    }
                    SellProduct.EmployeeId = x1.EmployeeId;

                    SellProduct.EmployeeId = x1.EmployeeId;

                    if (SellProduct.DirectSellProductId == 0)
                        dataContext.DirectSellProducts.InsertOnSubmit(SellProduct);
                    dataContext.SubmitChanges();
                });

                transaction.Commit();
                IsCompleted = true;
                response.DirectSellId = Sell.DirectSellId;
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
