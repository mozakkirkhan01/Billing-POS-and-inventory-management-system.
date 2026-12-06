using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Dynamic;
using Shiv;
using ShivTextile.Models;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/gstReport")]
    public class SellGstReportController : ApiController
    {
        public class ReportDateModel
        {
            public Sell Sell { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public int SellId { get; set; }
            public string HSNCode { get; set; }
            public string SearchType { get; set; }
            public decimal GSTPercentage { get; set; }
            public int EmployeeId { get; set; }
            public int? ShopId { get; set; }
        }

        [HttpPost]
        [Route("HsnList")]
        public ExpandoObject HsnList(Product model)
        {
            dynamic response = new ExpandoObject();
            ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
            try
            {
                var list = (from p in dataContext.Products
                            select new
                            {
                                //p.ProductId,
                                p.HSNCode
                            }).Distinct().ToList();
                response.HsnList = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("GstDirectReturnList")]
        public ExpandoObject GstDirectReturnList(ReportDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.ReturnDirectSells
                           join s1 in dataContext.DirectSells on d1.DirectSellId equals s1.DirectSellId
                           where (model.FromDate.Date <= d1.ReturnDate.Date)
                           && (model.ToDate.Date >= d1.ReturnDate.Date)
                           && (model.GSTPercentage == d1.GSTPercentage || model.GSTPercentage == 0)
                           //orderby d1.SellId descending
                           select new
                           {
                               d1.DirectSellId,
                               d1.ReturnDate,
                               s1.InvoiceNo,
                               s1.InvoiceDate,
                               s1.CustomerName,
                               s1.MobileNo,
                               Quantity = d1.ReturnQuantity,
                               d1.SellingPrice,
                               d1.DiscountPercentage,
                               d1.DiscountAmount,
                               d1.BasicAmount,
                               d1.GSTPercentage,
                               s1.TotalAmount,
                               d1.TaxableAmount,
                               d1.CGSTAmount,
                               d1.SGSTAmount,
                               d1.IGSTAmount,
                               d1.GrossAmount,
                               NetAmount = Math.Round((s1.NetAmount), MidpointRounding.AwayFromZero),
                               ProductName = dataContext.DirectSellProducts.Where(x => x.DirectSellProductId == d1.DirectSellProductId).FirstOrDefault().ProductName,
                               s1.RoundOff,
                               s1.GrandTotal,
                               s1.SellStatus,
                               CreatedName = dataContext.Employees.Where(x => x.EmployeeId == s1.CreatedBy).First().EmployeeName,
                               SellsName = dataContext.Employees.Where(x => x.EmployeeId == s1.EmployeeId).First().EmployeeName,
                               //d1.ShopId,
                               //s1.ShopName
                           };

                if (model.SearchType == "2")
                {
                    ResponseMessage.GstDirectReturnList = list.ToList().OrderByDescending(x => x.GSTPercentage);
                }
                else
                {
                    ResponseMessage.GstDirectReturnList = list.ToList();
                }
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("GstDirectSellList")]
        public ExpandoObject GstDirectSellList(ReportDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.DirectSells
                           join s1 in dataContext.DirectSellProducts on d1.DirectSellId equals s1.DirectSellId
                           where (model.FromDate.Date <= d1.InvoiceDate.Date)
                           && (model.ToDate.Date >= d1.InvoiceDate.Date)
                           && (model.GSTPercentage == s1.GSTPercentage || model.GSTPercentage == 0)
                           //orderby d1.SellId descending
                           select new
                           {
                               d1.DirectSellId,
                               d1.InvoiceDate,
                               d1.InvoiceNo,
                               d1.CustomerName,
                               d1.MobileNo,
                               s1.Quantity,
                               s1.SellingPrice,
                               s1.DiscountPercentage,
                               s1.DiscountAmount,
                               s1.BasicAmount,
                               s1.GSTPercentage,
                               d1.TotalAmount,
                               s1.TaxableAmount,
                               s1.CGSTAmount,
                               s1.SGSTAmount,
                               s1.IGSTAmount,
                               s1.GrossAmount,
                               NetAmount = Math.Round((d1.NetAmount), MidpointRounding.AwayFromZero),
                               s1.ProductName,
                               d1.RoundOff,
                               d1.GrandTotal,
                               d1.SellStatus,
                               CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).First().EmployeeName,
                               SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).First().EmployeeName,
                               //d1.ShopId,
                               //s1.ShopName
                           };

                if (model.SearchType == "2")
                {
                    ResponseMessage.GstDirectSellList = list.ToList().OrderByDescending(x => x.GSTPercentage);
                }
                else
                {
                    ResponseMessage.GstDirectSellList = list.ToList();
                }
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("GstSellList")]
        public ExpandoObject GstSellList(ReportDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.Sells
                           join s1 in dataContext.SellProducts on d1.SellId equals s1.SellId
                           join s2 in dataContext.ProductStocks on s1.ProductStockId equals s2.ProductStockId
                           join s3 in dataContext.Products on s2.ProductId equals s3.ProductId
                           join u in dataContext.Units on s3.UnitId equals u.UnitId
                           join s4 in dataContext.Sizes on s2.SizeId equals s4.SizeId
                           where (model.FromDate.Date <= d1.InvoiceDate.Date)
                           && (model.ToDate.Date >= d1.InvoiceDate.Date)
                           && (model.HSNCode == s3.HSNCode || model.HSNCode == null)
                           && (model.GSTPercentage == s1.GSTPercentage || model.GSTPercentage == 0)
                           //orderby d1.SellId descending
                           select new
                           {
                               d1.SellId,
                               d1.InvoiceDate,
                               d1.InvoiceNo,
                               d1.CustomerName,
                               d1.MobileNo,
                               s1.Quantity,
                               s1.SellingPrice,
                               s1.DiscountPercentage,
                               s1.DiscountAmount,
                               s1.BasicAmount,
                               s1.GSTPercentage,
                               d1.TotalAmount,
                               s1.TaxableAmount,
                               s1.CGSTAmount,
                               s1.SGSTAmount,
                               s1.IGSTAmount,
                               s1.GrossAmount,
                               s3.ProductName,
                               u.UnitName,
                               s4.SizeName,
                               s3.HSNCode,
                               s2.StockCode,
                               NetAmount = Math.Round((d1.NetAmount), MidpointRounding.AwayFromZero),
                               //d1.NetAmount,
                               d1.RoundOff,
                               d1.GrandTotal,
                               d1.SellStatus,
                               CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).First().EmployeeName,
                               SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).First().EmployeeName,
                               //d1.ShopId,
                               //s1.ShopName
                           };
                if (model.SearchType == "1")
                {
                    ResponseMessage.GstSellList = list.ToList().OrderByDescending(x => x.HSNCode);

                }
                else if (model.SearchType == "2")
                {
                    ResponseMessage.GstSellList = list.ToList().OrderByDescending(x => x.GSTPercentage);
                }
                else
                {
                    ResponseMessage.GstSellList = list.ToList();
                }
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        public class MergeSellListModel
        {
            public int SellId { get; set; }
            public int DirectSellId { get; set; }
            public DateTime InvoiceDate { get; set; }
            public string InvoiceNo { get; set; }
            public string CustomerName { get; set; }
            public string CategoryName { get; set; }
            public string MobileNo { get; set; }
            public decimal Quantity { get; set; }
            public decimal ReturnQuantity { get; set; }
            public decimal SoldQuantity { get; set; }
            public decimal SellingPrice { get; set; }
            public decimal DiscountAmount { get; set; }
            public decimal DiscountPercentage { get; set; }
            public decimal BasicAmount { get; set; }
            public decimal GSTPercentage { get; set; }
            public decimal TaxableAmount { get; set; }
            public decimal CGSTAmount { get; set; }
            public decimal SGSTAmount { get; set; }
            public decimal IGSTAmount { get; set; }
            public decimal GrossAmount { get; set; }
            public decimal GrandTotal { get; set; }
            public string ProductName { get; set; }
            public string UnitName { get; set; }
            public string SizeName { get; set; }
            public string HSNCode { get; set; }
            public string StockCode { get; set; }
            public string CreatedName { get; set; }
            public string SellsName { get; set; }
            public DateTime ReturnDate { get; set; }
            public int? EmployeeId { get; set; }
            public int CreatedBy { get; set; }
            public string ReturnByName { get; set; }
        }

        [HttpPost]
        [Route("MergeSellList")]
        public ExpandoObject MergeSellList(ReportDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

                var employees = dataContext.Employees.ToList();
                // Helper method to break the list into smaller batches
                IEnumerable<List<T>> SplitList<T>(List<T> items, int size = 1000)
                {
                    for (int i = 0; i < items.Count; i += size)
                    {
                        yield return items.GetRange(i, Math.Min(size, items.Count - i));
                    }
                }

                // Retrieve sells filtered by date range
                var sells = dataContext.Sells
                    .Where(s => model.FromDate.Date <= s.InvoiceDate.Date && model.ToDate.Date >= s.InvoiceDate.Date && (model.ShopId == dataContext.Employees.First(e => e.EmployeeId == s.CreatedBy).ShopId || model.ShopId == null))
                    .OrderBy(s => s.InvoiceDate)
                    //.ThenBy(s => s.SellId)
                    .ToList();

                var sellIds = sells.Select(s => s.SellId).ToList();
                var allSellProducts = new List<SellProduct>();

                // Retrieve SellProducts in batches
                foreach (var batch in SplitList(sellIds))
                {
                    var batchSellProducts = dataContext.SellProducts
                        .Where(sp => batch.Contains(sp.SellId))
                        .ToList();
                    allSellProducts.AddRange(batchSellProducts);
                }

                var productStockIds = allSellProducts.Select(sp => sp.ProductStockId).ToList();
                var allProductStocks = new List<ProductStock>();

                // Retrieve ProductStocks in batches
                foreach (var batch in SplitList(productStockIds))
                {
                    var batchProductStocks = dataContext.ProductStocks
                        .Where(ps => batch.Contains(ps.ProductStockId))
                        .ToList();
                    allProductStocks.AddRange(batchProductStocks);
                }

                var productIds = allProductStocks.Select(ps => ps.ProductId).ToList();
                var allProducts = new List<Product>();

                // Retrieve Products in batches
                foreach (var batch in SplitList(productIds))
                {
                    var batchProducts = dataContext.Products
                        .Where(p => batch.Contains(p.ProductId))
                        .ToList();
                    allProducts.AddRange(batchProducts);
                }

                // Retrieve categories, units, and sizes
                var categories = dataContext.Categories.ToList();
                var units = dataContext.Units.ToList();
                var sizes = dataContext.Sizes.ToList();

                var mergeSellLists = new List<MergeSellListModel>();

                foreach (var sellProduct in allSellProducts)
                {
                    var sell = sells.First(p => p.SellId == sellProduct.SellId);

                    var productStock = allProductStocks.FirstOrDefault(pp => pp.ProductStockId == sellProduct.ProductStockId);
                    if (productStock == null) continue; // Skip if no matching ProductStock found

                    var product = allProducts.FirstOrDefault(c => c.ProductId == productStock.ProductId);
                    var category = product != null ? categories.FirstOrDefault(c => c.CategoryId == product.CategoryId) : null;
                    var unit = product != null ? units.FirstOrDefault(u => u.UnitId == product.UnitId) : null;
                    var size = sizes.FirstOrDefault(s => s.SizeId == productStock.SizeId); // If needed

                    //if (model.FromDate.Date <= sell.InvoiceDate.Date && model.ToDate.Date >= sell.InvoiceDate.Date && (model.EmployeeId == sell.EmployeeId || model.EmployeeId == 0))
                    //{
                    mergeSellLists.Add(new MergeSellListModel
                    {
                        InvoiceDate = sell.InvoiceDate,
                        InvoiceNo = sell.InvoiceNo,
                        CustomerName = sell.CustomerName,
                        MobileNo = sell.MobileNo,
                        Quantity = sellProduct.Quantity,
                        CategoryName = category?.CategoryName,
                        SellingPrice = sellProduct.SellingPrice,
                        DiscountPercentage = sellProduct.DiscountPercentage,
                        DiscountAmount = sellProduct.DiscountAmount,
                        BasicAmount = sellProduct.BasicAmount,
                        GSTPercentage = sellProduct.GSTPercentage,
                        TaxableAmount = sellProduct.TaxableAmount,
                        CGSTAmount = sellProduct.CGSTAmount,
                        SGSTAmount = sellProduct.SGSTAmount,
                        IGSTAmount = sellProduct.IGSTAmount,
                        GrossAmount = sellProduct.GrossAmount,
                        ProductName = product?.ProductName,
                        UnitName = unit?.UnitName,
                        SizeName = size?.SizeName,
                        HSNCode = product?.HSNCode,
                        StockCode = productStock.StockCode,
                        CreatedName = employees.FirstOrDefault(x => x.EmployeeId == sell.CreatedBy)?.EmployeeName,
                        SellsName = employees.FirstOrDefault(x => x.EmployeeId == sell.EmployeeId)?.EmployeeName,
                    });
                    //}
                }


                // Retrieve sells filtered by date range
                var directSells = dataContext.DirectSells
                    .Where(s => model.FromDate.Date <= s.InvoiceDate.Date && model.ToDate.Date >= s.InvoiceDate.Date && (model.ShopId == dataContext.Employees.First(e => e.EmployeeId == s.CreatedBy).ShopId || model.ShopId == null))
                    .OrderBy(s => s.InvoiceDate)
                    //.ThenBy(s => s.SellId)
                    .ToList();

                var directSellId = directSells.Select(s => s.DirectSellId).ToList();
                var allDirectSellProduct = new List<DirectSellProduct>();
                // Retrieve SellProducts in batches
                foreach (var batch in SplitList(directSellId))
                {
                    var batchDirectSellProduct = dataContext.DirectSellProducts
                        .Where(sp => batch.Contains(sp.DirectSellId))
                        .ToList();
                    allDirectSellProduct.AddRange(batchDirectSellProduct);
                }

                foreach (var sellProduct in allDirectSellProduct)
                {
                    var sell = directSells.FirstOrDefault(p => p.DirectSellId == sellProduct.DirectSellId);

                    //if (model.FromDate.Date <= sell.InvoiceDate.Date && model.ToDate.Date >= sell.InvoiceDate.Date && (model.EmployeeId == sell.EmployeeId || model.EmployeeId == 0))
                    //{
                    mergeSellLists.Add(new MergeSellListModel
                    {
                        InvoiceDate = sell.InvoiceDate,
                        InvoiceNo = "D" + sell.InvoiceNo,
                        CustomerName = sell.CustomerName,
                        MobileNo = sell.MobileNo,
                        Quantity = sellProduct.Quantity,
                        SellingPrice = sellProduct.SellingPrice,
                        DiscountPercentage = sellProduct.DiscountPercentage,
                        DiscountAmount = sellProduct.DiscountAmount,
                        BasicAmount = sellProduct.BasicAmount,
                        GSTPercentage = sellProduct.GSTPercentage,
                        TaxableAmount = sellProduct.TaxableAmount,
                        CGSTAmount = sellProduct.CGSTAmount,
                        SGSTAmount = sellProduct.SGSTAmount,
                        IGSTAmount = sellProduct.IGSTAmount,
                        GrossAmount = sellProduct.GrossAmount,
                        ProductName = sellProduct.ProductName,
                        CreatedName = employees.FirstOrDefault(x => x.EmployeeId == sell.CreatedBy)?.EmployeeName,
                        SellsName = employees.FirstOrDefault(x => x.EmployeeId == sell.EmployeeId)?.EmployeeName,
                    });
                    //}
                }


                ResponseMessage.MergeSellList = mergeSellLists.OrderByDescending(x => x.InvoiceDate);
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("MergeReturnList")]
        public ExpandoObject MergeReturnList(ReportDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                List<MergeSellListModel> merges = new List<MergeSellListModel>();
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.ReturnProducts
                           join s1 in dataContext.SellProducts on d1.SellProductId equals s1.SellProductId
                           join s in dataContext.Sells on s1.SellId equals s.SellId
                           join s2 in dataContext.ProductStocks on d1.ProductStockId equals s2.ProductStockId
                           join s3 in dataContext.Products on s2.ProductId equals s3.ProductId
                           join u in dataContext.Units on s3.UnitId equals u.UnitId
                           join s4 in dataContext.Sizes on s2.SizeId equals s4.SizeId
                           where (model.FromDate.Date <= d1.ReturnDate.Date)
                           && (model.ToDate.Date >= d1.ReturnDate.Date)
                           && (model.EmployeeId == 0 || model.EmployeeId == d1.ReturnBy)
                           && (model.ShopId == dataContext.Employees.First(e => e.EmployeeId == d1.ReturnBy).ShopId || model.ShopId == null)

                           orderby d1.ReturnDate descending
                           select new MergeSellListModel
                           {
                               ReturnDate = d1.ReturnDate,
                               InvoiceDate = s.InvoiceDate,
                               InvoiceNo = s.InvoiceNo,
                               CustomerName = s.CustomerName,
                               MobileNo = s.MobileNo,
                               ReturnQuantity = d1.ReturnQuantity,
                               SoldQuantity = d1.SoldQuantity,
                               SellingPrice = d1.SellingPrice,
                               DiscountPercentage = d1.DiscountPercentage,
                               DiscountAmount = d1.DiscountAmount,
                               BasicAmount = d1.BasicAmount,
                               GSTPercentage = d1.GSTPercentage,
                               TaxableAmount = d1.TaxableAmount,
                               CGSTAmount = d1.CGSTAmount,
                               SGSTAmount = d1.SGSTAmount,
                               IGSTAmount = d1.IGSTAmount,
                               GrossAmount = d1.GrossAmount,
                               ProductName = s3.ProductName,
                               UnitName = u.UnitName,
                               SizeName = s4.SizeName,
                               HSNCode = s3.HSNCode,
                               StockCode = s2.StockCode,
                               ReturnByName = dataContext.Employees.Where(x => x.EmployeeId == d1.ReturnBy).FirstOrDefault().EmployeeName,
                               CreatedName = dataContext.Employees.Where(x => x.EmployeeId == s.CreatedBy).First().EmployeeName,
                               SellsName = dataContext.Employees.Where(x => x.EmployeeId == s.EmployeeId).First().EmployeeName,
                           };

                merges.AddRange(list);

                var list2 = (from d1 in dataContext.ReturnDirectSells
                             join s1 in dataContext.DirectSells on d1.DirectSellId equals s1.DirectSellId
                             where (model.FromDate.Date <= d1.ReturnDate.Date)
                             && (model.ToDate.Date >= d1.ReturnDate.Date)
                             && (model.EmployeeId == 0 || model.EmployeeId == d1.ReturnBy)
                             && (model.ShopId == dataContext.Employees.First(e => e.EmployeeId == d1.ReturnBy).ShopId || model.ShopId == null)

                             orderby d1.ReturnDate descending
                             select new MergeSellListModel
                             {
                                 ReturnDate = d1.ReturnDate,
                                 InvoiceNo = "D" + s1.InvoiceNo,
                                 InvoiceDate = s1.InvoiceDate,
                                 CustomerName = s1.CustomerName,
                                 MobileNo = s1.MobileNo,
                                 ReturnQuantity = d1.ReturnQuantity,
                                 SoldQuantity = d1.SoldQuantity,
                                 SellingPrice = d1.SellingPrice,
                                 DiscountPercentage = d1.DiscountPercentage,
                                 DiscountAmount = d1.DiscountAmount,
                                 BasicAmount = d1.BasicAmount,
                                 GSTPercentage = d1.GSTPercentage,
                                 TaxableAmount = d1.TaxableAmount,
                                 CGSTAmount = d1.CGSTAmount,
                                 SGSTAmount = d1.SGSTAmount,
                                 IGSTAmount = d1.IGSTAmount,
                                 GrossAmount = d1.GrossAmount,
                                 ReturnByName = dataContext.Employees.Where(x => x.EmployeeId == d1.ReturnBy).FirstOrDefault().EmployeeName,
                                 ProductName = dataContext.DirectSellProducts.Where(x => x.DirectSellProductId == d1.DirectSellProductId).FirstOrDefault().ProductName,
                                 CreatedName = dataContext.Employees.Where(x => x.EmployeeId == s1.CreatedBy).First().EmployeeName,
                                 SellsName = dataContext.Employees.Where(x => x.EmployeeId == s1.EmployeeId).First().EmployeeName,
                             }).ToList();

                merges.AddRange(list2);
                ResponseMessage.MergeReturnList = merges;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        public class SellDateModel
        {
            public DirectSell Sell { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public int DirectSellId { get; set; }
            public int EmployeeId { get; set; }
        }
        public class summaryModel
        {
            public string SellsName { get; set; }
            public decimal TotalSaleAmount { get; set; }
            public decimal TotalSales { get; set; }
            public decimal TotalSaleItem { get; set; }
        }

        [HttpPost]
        [Route("CompleteBillerReport")]
        public ExpandoObject CompleteBillerReport(SellDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                List<MergeSellListModel> merges = new List<MergeSellListModel>();
                var list = (from d1 in dataContext.Sells
                                //join s in dataContext.SellProducts on d1.SellId equals s.SellId
                            where (model.FromDate.Date <= d1.InvoiceDate.Date)
                            && (model.ToDate.Date >= d1.InvoiceDate.Date)
                            && (model.EmployeeId == d1.CreatedBy || model.EmployeeId == 0)
                            orderby d1.SellId descending
                            select new MergeSellListModel
                            {
                                SellId = d1.SellId,
                                GrandTotal = d1.GrandTotal,
                                EmployeeId = d1.EmployeeId != 0 ? d1.EmployeeId : 0,
                                CreatedBy = d1.CreatedBy,
                                CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).FirstOrDefault().EmployeeName,
                                SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).FirstOrDefault().EmployeeName,
                            }).ToList();

                merges.AddRange(list);

                var list2 = (from d1 in dataContext.DirectSells
                                 //join s in dataContext.DirectSellProducts on d1.DirectSellId equals s.DirectSellId
                             where (model.FromDate.Date <= d1.InvoiceDate.Date)
                             && (model.ToDate.Date >= d1.InvoiceDate.Date)
                             && (model.EmployeeId == d1.CreatedBy || model.EmployeeId == 0)
                             orderby d1.DirectSellId descending
                             select new MergeSellListModel
                             {
                                 GrandTotal = d1.GrandTotal,
                                 EmployeeId = d1.EmployeeId != 0 ? d1.EmployeeId : 0,
                                 CreatedBy = d1.CreatedBy,
                                 CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).FirstOrDefault().EmployeeName,
                                 SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).FirstOrDefault().EmployeeName,
                             }).ToList();


                merges.AddRange(list2);

                List<summaryModel> summaries = new List<summaryModel>();

                foreach (var data in merges.GroupBy(x => x.CreatedBy))
                {
                    summaryModel summaryModel = new summaryModel();
                    summaryModel.SellsName = data.FirstOrDefault().CreatedName;
                    summaryModel.TotalSaleAmount = data.Where(x => x.CreatedBy == data.Key).Sum(y => y.GrandTotal);
                    summaryModel.TotalSales = data.Where(x => x.CreatedBy == data.Key).Count();
                    summaries.Add(summaryModel);
                }

                ResponseMessage.CompleteBillerReport = summaries;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("CompleteSellsManReport")]
        public ExpandoObject CompleteSellsManReport(SellDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                List<MergeSellListModel> merges = new List<MergeSellListModel>();
                var list = (from d1 in dataContext.Sells
                                //join s in dataContext.SellProducts on d1.SellId equals s.SellId
                            where (model.FromDate.Date <= d1.InvoiceDate.Date)
                            && (model.ToDate.Date >= d1.InvoiceDate.Date)
                            && (model.EmployeeId == d1.EmployeeId || model.EmployeeId == 0)
                            orderby d1.SellId descending
                            select new MergeSellListModel
                            {
                                GrandTotal = d1.GrandTotal,
                                EmployeeId = d1.EmployeeId != 0 ? d1.EmployeeId : 0,
                                CreatedBy = d1.CreatedBy,
                                CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).FirstOrDefault().EmployeeName,
                                SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).FirstOrDefault().EmployeeName,
                            }).ToList();


                merges.AddRange(list);

                var list2 = (from d1 in dataContext.DirectSells
                                 //join s in dataContext.DirectSellProducts on d1.DirectSellId equals s.DirectSellId
                             where (model.FromDate.Date <= d1.InvoiceDate.Date)
                             && (model.ToDate.Date >= d1.InvoiceDate.Date)
                             && (model.EmployeeId == d1.EmployeeId || model.EmployeeId == 0)
                             orderby d1.DirectSellId descending
                             select new MergeSellListModel
                             {
                                 GrandTotal = d1.GrandTotal,
                                 EmployeeId = d1.EmployeeId != 0 ? d1.EmployeeId : 0,
                                 CreatedBy = d1.CreatedBy,
                                 CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).FirstOrDefault().EmployeeName,
                                 SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).FirstOrDefault().EmployeeName,
                             }).ToList();


                merges.AddRange(list2);

                List<summaryModel> summaries = new List<summaryModel>();

                foreach (var data in merges.GroupBy(x => x.EmployeeId))
                {
                    summaryModel summaryModel = new summaryModel();
                    summaryModel.SellsName = data.FirstOrDefault().SellsName;
                    summaryModel.TotalSaleAmount = data.Where(x => x.EmployeeId == data.Key).Sum(y => y.GrandTotal);
                    summaryModel.TotalSales = data.Count();
                    summaries.Add(summaryModel);
                }

                ResponseMessage.CompleteSellsManReport = summaries;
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
                            where (model.FromDate.Date <= d1.InvoiceDate.Date)
                            && (model.ToDate.Date >= d1.InvoiceDate.Date)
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
                                d1.RoundOff,
                                d1.GrandTotal,
                                d1.SellStatus,
                                d1.EmployeeId,
                                CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).FirstOrDefault().EmployeeName,
                                SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).FirstOrDefault().EmployeeName,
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

                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }


        [HttpPost]
        [Route("GstReturnList")]
        public ExpandoObject GstReturnList(ReportDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from r in dataContext.ReturnProducts
                           join s1 in dataContext.SellProducts on r.SellProductId equals s1.SellProductId
                           join d1 in dataContext.Sells on r.SellId equals d1.SellId
                           join s2 in dataContext.ProductStocks on s1.ProductStockId equals s2.ProductStockId
                           join s3 in dataContext.Products on s2.ProductId equals s3.ProductId
                           join u in dataContext.Units on s3.UnitId equals u.UnitId
                           join s4 in dataContext.Sizes on s2.SizeId equals s4.SizeId
                           where (model.FromDate.Date <= r.ReturnDate.Date)
                           && (model.ToDate.Date >= r.ReturnDate.Date)
                           && (model.HSNCode == s3.HSNCode || model.HSNCode == null)
                           && (model.GSTPercentage == s1.GSTPercentage || model.GSTPercentage == 0)
                           //orderby d1.SellId descending
                           select new
                           {
                               d1.SellId,
                               d1.InvoiceDate,
                               d1.InvoiceNo,
                               d1.CustomerName,
                               d1.MobileNo,
                               Quantity = r.ReturnQuantity,
                               r.SellingPrice,
                               r.DiscountPercentage,
                               r.DiscountAmount,
                               r.BasicAmount,
                               r.GSTPercentage,
                               d1.TotalAmount,
                               r.TaxableAmount,
                               r.CGSTAmount,
                               r.SGSTAmount,
                               r.IGSTAmount,
                               r.GrossAmount,
                               s3.ProductName,
                               u.UnitName,
                               s4.SizeName,
                               s3.HSNCode,
                               s2.StockCode,
                               NetAmount = Math.Round((d1.NetAmount), MidpointRounding.AwayFromZero),
                               //d1.NetAmount,
                               d1.RoundOff,
                               d1.GrandTotal,
                               d1.SellStatus,
                               CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).First().EmployeeName,
                               SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).First().EmployeeName,
                               //d1.ShopId,
                               //s1.ShopName
                           };
                if (model.SearchType == "1")
                {
                    ResponseMessage.GstReturnList = list.ToList().OrderByDescending(x => x.HSNCode);

                }
                else if (model.SearchType == "2")
                {
                    ResponseMessage.GstReturnList = list.ToList().OrderByDescending(x => x.GSTPercentage);
                }
                else
                {
                    ResponseMessage.GstReturnList = list.ToList();
                }
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        public class DateModel
        {
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public int? ShopId { get; set; }
            public Sell GetSell { get; set; }
            public DirectSell GetDirectSell { get; set; }
            public int? CategoryId { get; set; }   // added
        }
        public class billModel
        {
            public DateTime BillDate { get; set; }
            public int SellId { get; set; }
            public decimal SellAmount { get; set; }
            public decimal DirectSellAmount { get; set; }
            public decimal FinalAmount { get; set; }
            public string ShopName { get; set; }
            public string Address { get; set; }
            public string CategoryName { get; set; }
            public decimal Quantity { get; set; }
        }

        //[HttpPost]
        //[Route("SellDaybookReport")]
        //public ExpandoObject SellDaybookReport(DateModel model)
        //{
        //    dynamic response = new ExpandoObject();
        //    try
        //    {
        //        ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

        //        List<billModel> sell = (from pc in dataContext.Sells
        //                                join e in dataContext.Employees on pc.CreatedBy equals e.EmployeeId
        //                                join s in dataContext.Shops on e.ShopId equals s.ShopId
        //                                where (model.FromDate == null || model.FromDate <= pc.InvoiceDate.Date)
        //                                && (model.ToDate == null || model.ToDate >= pc.InvoiceDate.Date)
        //                                && (model.ShopId == null || model.ShopId == s.ShopId)
        //                                select new billModel
        //                                {
        //                                    SellId = pc.SellId,
        //                                    BillDate = pc.InvoiceDate,
        //                                    SellAmount = pc.GrandTotal,
        //                                    DirectSellAmount = 0,
        //                                    ShopName = s.ShopName,
        //                                    Address = s.Address
        //                                }).GroupBy(x => x.SellId).Select(group => group.First()).ToList(); // Select the first element of each group


        //        var directSell = (from pc in dataContext.DirectSells
        //                          join e in dataContext.Employees on pc.CreatedBy equals e.EmployeeId
        //                          join s in dataContext.Shops on e.ShopId equals s.ShopId
        //                          where (model.FromDate == null || model.FromDate <= pc.InvoiceDate.Date)
        //                          && (model.ToDate == null || model.ToDate >= pc.InvoiceDate.Date)
        //                          && (model.ShopId == null || model.ShopId == s.ShopId)
        //                          select new billModel
        //                          {
        //                              SellId = pc.DirectSellId,
        //                              BillDate = pc.InvoiceDate,
        //                              SellAmount = 0,
        //                              DirectSellAmount = pc.GrandTotal,
        //                              ShopName = s.ShopName,
        //                              Address = s.Address
        //                          }).GroupBy(x => x.SellId).Select(group => group.First()).ToList(); // Select the first element of each group

        //        sell.AddRange(directSell);

        //        sell = sell.GroupBy(x => new { x.BillDate.Date, x.ShopName }).Select(x => new billModel
        //        {
        //            BillDate = x.Key.Date,
        //            ShopName = x.Key.ShopName,
        //            Address = x.First().Address,
        //            SellAmount = x.Sum(y => y.SellAmount),
        //            DirectSellAmount = x.Sum(y => y.DirectSellAmount),
        //            FinalAmount = x.Sum(y => y.SellAmount) + x.Sum(y => y.DirectSellAmount)
        //        }).OrderByDescending(x => x.BillDate).ToList();

        //        response.SellDaybookReport = sell;

        //        response.Message = ConstantData.SuccessMessage;
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Message = ex.Message;
        //    }
        //    return response;
        //}
        [HttpPost]
        [Route("SellDaybookReport")]
        public ExpandoObject SellDaybookReport(DateModel model)
        {
            dynamic response = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

                var sell = (from pc in dataContext.Sells
                            join e in dataContext.Employees on pc.CreatedBy equals e.EmployeeId
                            join s in dataContext.Shops on e.ShopId equals s.ShopId
                            join sp in dataContext.SellProducts on pc.SellId equals sp.SellId
                            join ps in dataContext.ProductStocks on sp.ProductStockId equals ps.ProductStockId
                            join p in dataContext.Products on ps.ProductId equals p.ProductId
                            join c in dataContext.Categories on p.CategoryId equals c.CategoryId
                            where (model.FromDate == null || model.FromDate <= pc.InvoiceDate.Date)
                            && (model.ToDate == null || model.ToDate >= pc.InvoiceDate.Date)
                            && (model.ShopId == null || model.ShopId == s.ShopId)
                            && (model.CategoryId == null || model.CategoryId == 0 || model.CategoryId == c.CategoryId)
                            select new
                            {
                                pc.InvoiceDate,
                                s.ShopName,
                                s.Address,
                                c.CategoryName,
                                sp.GrossAmount,
                                sp.Quantity,
                            }).ToList()
                            .GroupBy(x => new { x.InvoiceDate.Date, x.ShopName, x.CategoryName })
                            .Select(g => new billModel
                            {
                                BillDate = g.Key.Date,
                                ShopName = g.Key.ShopName,
                                CategoryName = g.Key.CategoryName,
                                Address = g.First().Address,
                                SellAmount = g.Sum(y => y.GrossAmount),
                                DirectSellAmount = 0,
                                FinalAmount = g.Sum(y => y.GrossAmount),
                                Quantity = g.Sum(y => y.Quantity)
                            }).OrderByDescending(x => x.BillDate).ToList();

                response.SellDaybookReport = sell;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("CategoryQuantityReport")]
        public ExpandoObject CategoryQuantityReport(DateModel model)
        {
            dynamic response = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

                var list = (from c in dataContext.Categories
                            select new
                            {
                                c.CategoryId,
                                c.CategoryName,
                                TotalQuantity = (from p in dataContext.Products
                                                 join ps in dataContext.ProductStocks on p.ProductId equals ps.ProductId
                                                 join sp in dataContext.SellProducts on ps.ProductStockId equals sp.ProductStockId
                                                 join s in dataContext.Sells on sp.SellId equals s.SellId
                                                 join e in dataContext.Employees on s.CreatedBy equals e.EmployeeId
                                                 where p.CategoryId == c.CategoryId
                                                 && (model.FromDate == null || model.FromDate <= s.InvoiceDate.Date)
                                                 && (model.ToDate == null || model.ToDate >= s.InvoiceDate.Date)
                                                 && (model.ShopId == null || model.ShopId == e.ShopId)
                                                 select (decimal?)sp.Quantity).Sum() ?? 0
                            }).ToList();

                response.TopCategories = list.OrderByDescending(x => x.TotalQuantity).Take(5).ToList();
                response.BottomCategories = list.OrderBy(x => x.TotalQuantity).Take(5).ToList();
                response.BottomCategoriesExcludingZero = list.Where(x => x.TotalQuantity > 0)
                                                               .OrderBy(x => x.TotalQuantity)
                                                               .Take(5).ToList();   // added
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

    }
}
