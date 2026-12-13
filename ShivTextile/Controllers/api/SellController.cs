using Shiv;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Dynamic;
using System.Linq;
using System.Web.Http;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/Sell")]
    public class SellController : ApiController
    {

        public class summaryModel
        {
            public string SellsName { get; set; }
            public decimal TotalSaleAmount { get; set; }
            public decimal TotalSales { get; set; }
            public decimal TotalSaleItem { get; set; }

        }

        [HttpPost]
        [Route("SaleBillerReport")]
        public ExpandoObject SaleBillerReport(SellDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = (from d1 in dataContext.Sells
                            where (model.FromDate.Date <= d1.InvoiceDate.Date)
                            && (model.ToDate.Date >= d1.InvoiceDate.Date)
                            && (model.EmployeeId == d1.CreatedBy || model.EmployeeId == 0)
                            select new
                            {
                                d1.SellId,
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
                                d1.CreatedBy,
                                CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).FirstOrDefault().EmployeeName,
                                SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).FirstOrDefault().EmployeeName,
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

                ResponseMessage.SaleBillerReport = summaries;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("SaleSummaryReport")]
        public ExpandoObject SaleSummaryReport(SellDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = (from d1 in dataContext.Sells
                            where (model.FromDate.Date <= d1.InvoiceDate.Date)
                            && (model.ToDate.Date >= d1.InvoiceDate.Date)
                            && (model.EmployeeId == d1.EmployeeId || model.EmployeeId == 0)
                            select new
                            {
                                d1.SellId,
                                d1.InvoiceDate,
                                d1.InvoiceNo,
                                d1.CustomerName,
                                d1.DuesAmount,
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

                ResponseMessage.SaleSummaryReport = summaries;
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
            public int SellProductId { get; set; }
            public int ProductStockId { get; set; }
            public int ProductId { get; set; }
            public DateTime InvoiceDate { get; set; }
            public string InvoiceNo { get; set; }
            public string CustomerName { get; set; }
            public string CategoryName { get; set; }
            public string MobileNo { get; set; }
            public decimal Quantity { get; set; }
            public decimal ReturnQuantity { get; set; }
            public decimal SoldQuantity { get; set; }
            public decimal MRP { get; set; }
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
            public DateTime UpdatedDate { get; set; }
            public DateTime ReturnDate { get; set; }
            public int SellingStatus { get; set; }
            public int? EmployeeId { get; set; }
            public string EmployeeName { get; set; }       // ← ADD THIS NEW PROPERTY

            public int CreatedBy { get; set; }
            public string ReturnByName { get; set; }
        }

        [HttpPost]
        [Route("BillDetail")]
        public ExpandoObject BillDetail(Sell model)
        {
            dynamic response = new ExpandoObject();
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
                    .Where(s => model.InvoiceNo == s.InvoiceNo)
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

                    var productStock = allProductStocks.First(pp => pp.ProductStockId == sellProduct.ProductStockId);
                    if (productStock == null) continue; // Skip if no matching ProductStock found

                    var product = allProducts.First(c => c.ProductId == productStock.ProductId);
                    var category = product != null ? categories.First(c => c.CategoryId == product.CategoryId) : null;
                    var unit = product != null ? units.First(u => u.UnitId == product.UnitId) : null;
                    var size = sizes.First(s => s.SizeId == productStock.SizeId); // If needed

                    //if (model.FromDate.Date <= sell.InvoiceDate.Date && model.ToDate.Date >= sell.InvoiceDate.Date && (model.EmployeeId == sell.EmployeeId || model.EmployeeId == 0))
                    //{
                    mergeSellLists.Add(new MergeSellListModel
                    {
                        InvoiceDate = sell.InvoiceDate,
                        InvoiceNo = sell.InvoiceNo,
                        CustomerName = sell.CustomerName,
                        MobileNo = sell.MobileNo,
                        SellId = sellProduct.SellId,
                        SellProductId = sellProduct.SellProductId,
                        ProductStockId = sellProduct.ProductStockId,
                        Quantity = sellProduct.Quantity,
                        CategoryName = category?.CategoryName,
                        MRP = sellProduct.MRP,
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
                        EmployeeId = sellProduct.EmployeeId,              // ✅ Store the ID
                        EmployeeName = employees.FirstOrDefault(x => x.EmployeeId == sellProduct.EmployeeId)?.EmployeeName ?? "Unknown", // ✅ Correct // ✅ Store the Name
                        UpdatedDate = sellProduct.UpdatedDate,
                        SellingStatus = (int)sellProduct.SellingStatus,
                        ProductName = product?.ProductName,
                        UnitName = unit?.UnitName,
                        SizeName = size?.SizeName,
                        HSNCode = product?.HSNCode,
                        ProductId = productStock.ProductId,
                        StockCode = productStock.StockCode,
                        CreatedName = employees.First(x => x.EmployeeId == sell.CreatedBy)?.EmployeeName,
                        SellsName = employees.First(x => x.EmployeeId == sell.EmployeeId)?.EmployeeName,

                        //AvailableQuantity = s1.Quantity + p1.Quantity,
                        //s2.DuesAmount,
                        //p1.ShopId,
                        //s3.ShopName,
                    });
                    //}
                }






                //var list = (from p1 in dataContext.SellProducts
                //            join s1 in dataContext.ProductStocks on p1.ProductStockId equals s1.ProductStockId
                //            join p2 in dataContext.Products on s1.ProductId equals p2.ProductId
                //            join u1 in dataContext.Units on p2.UnitId equals u1.UnitId
                //            join s2 in dataContext.Sells
                //            on p1.SellId equals s2.SellId
                //            join s3 in dataContext.Shops on p1.ShopId equals s3.ShopId
                //            where (model.SellId == s2.SellId)
                //            select new
                //            {
                //                p1.SellProductId,
                //                p1.SellId,
                //                p1.ProductStockId,
                //                s1.StockCode,
                //                s1.ProductId,
                //                p2.ProductName,
                //                p2.HSNCode,
                //                u1.UnitName,
                //                p1.MRP,
                //                p1.SellingPrice,
                //                p1.Quantity,
                //                AvailableQuantity = s1.Quantity + p1.Quantity,
                //                p1.BasicAmount,
                //                p1.DiscountPercentage,
                //                p1.DiscountAmount,
                //                p1.TaxableAmount,
                //                p1.GSTPercentage,
                //                p1.CGSTAmount,
                //                p1.SGSTAmount,
                //                p1.IGSTAmount,
                //                p1.GrossAmount,
                //                p1.UpdatedDate,
                //                p1.SellingStatus,
                //                s2.InvoiceNo,
                //                s2.CustomerName,
                //                s2.DuesAmount,
                //                p1.ShopId,
                //                s3.ShopName,
                //                CreatedName = dataContext.Employees.Where(x => x.EmployeeId == s2.CreatedBy).First().EmployeeName,
                //                SellsName = dataContext.Employees.Where(x => x.EmployeeId == s2.EmployeeId).First().EmployeeName,
                //            }).ToList();

                response.BillDetailList = mergeSellLists.OrderByDescending(x => x.InvoiceDate);
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        public class SellDateModel
        {
            public Sell Sell { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public int SellId { get; set; }
            public int EmployeeId { get; set; }
            public int ShopId { get; set; }
        }

        [HttpPost]
        [Route("DailySellList")]
        public ExpandoObject DailySellList(SellDateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.Sells
                               //join s1 in dataContext.Shops on d1.ShopId equals s1.ShopId
                               //join s1 in dataContext.Customers on d1.CustomerId equals s1.CustomerId
                           where (model.FromDate.Date <= d1.InvoiceDate.Date)
                           && (model.ToDate.Date >= d1.InvoiceDate.Date)
                           && (model.EmployeeId == d1.EmployeeId || model.EmployeeId == 0)
                           && (model.ShopId == dataContext.Employees.First(e => e.EmployeeId == d1.CreatedBy).ShopId || model.ShopId == 0)
                           orderby d1.SellId descending
                           select new
                           {
                               d1.SellId,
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
                               CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).First().EmployeeName,
                               SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).First().EmployeeName,
                               //d1.ShopId,
                               //s1.ShopName
                           };

                ResponseMessage.DailySellList = list.ToList();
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
            public int SellId { get; set; }
            public int? ShopId { get; set; }
            public string Status { get; set; }
        }

        [HttpPost]
        [Route("SellList")]
        public ExpandoObject SellList(DateModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

                // Helper method to break the list into smaller batches
                IEnumerable<List<T>> SplitList<T>(List<T> items, int size = 1000)
                {
                    for (int i = 0; i < items.Count; i += size)
                    {
                        yield return items.GetRange(i, Math.Min(size, items.Count - i));
                    }
                }


                // Step 1: Filter the sells based on the provided conditions
                var sells = dataContext.Sells.Where(x =>
                    (model.SellId == x.SellId || model.SellId == 0) &&
                    (model.FromDate <= x.InvoiceDate.Date || model.FromDate == null) &&
                    (model.ToDate >= x.InvoiceDate.Date || model.ToDate == null) &&
                    (model.ShopId == dataContext.Employees.First(e => e.EmployeeId == x.CreatedBy).ShopId || model.ShopId == null))
                    .ToList();

                // Extract the SellIds from the filtered sells list
                var sellIds = sells.Select(x => x.SellId).ToList();

                // Prepare lists to store the filtered return products
                var returnProductsBySellId = new List<ReturnProduct>();
                var returnProductsByNewSellId = new List<ReturnProduct>();

                // Step 2: Split SellIds into smaller batches and filter return products based on SellId
                foreach (var batch in SplitList(sellIds))
                {
                    var batchReturnProductsBySellId = dataContext.ReturnProducts
                        .Where(rp => batch.Contains(rp.SellId))
                        .ToList();
                    returnProductsBySellId.AddRange(batchReturnProductsBySellId);
                }

                // Step 3: Split SellIds into smaller batches and filter return products based on NewSellId
                foreach (var batch in SplitList(sellIds))
                {
                    var batchReturnProductsByNewSellId = dataContext.ReturnProducts
                        .Where(rp => batch.Contains((int)rp.NewSellId))
                        .ToList();
                    returnProductsByNewSellId.AddRange(batchReturnProductsByNewSellId);
                }

                var employees = dataContext.Employees.ToList();

                // Step 4: Construct the result list
                var list = sells.Select(d1 =>
                {
                    var returnAmtForNew = returnProductsByNewSellId
                        .Where(rp => rp.NewSellId == d1.SellId)
                        .Sum(rp => (decimal?)rp.GrossAmount) ?? 0m;
                    var oldSellId = returnProductsBySellId.FirstOrDefault(rp => rp.SellId == d1.SellId)?.SellId ?? 0;
                    var newSellId = returnProductsByNewSellId.FirstOrDefault(rp => rp.NewSellId == d1.SellId)?.NewSellId ?? 0;

                    return new
                    {
                        d1.SellId,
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
                        NetPayableAmount = Math.Round(d1.GrandTotal - returnAmtForNew, 2),
                        d1.SellStatus,
                        CreatedName = employees.FirstOrDefault(x => x.EmployeeId == d1.CreatedBy)?.EmployeeName,
                        SellsName = employees.FirstOrDefault(x => x.EmployeeId == d1.EmployeeId)?.EmployeeName,
                        OldSellId = oldSellId,
                        NewSellId = newSellId,
                        StatusName = oldSellId == d1.SellId
                            ? "Return"
                            : newSellId == d1.SellId
                                ? "New"
                                : "Normal"
                    };
                }).OrderByDescending(d1 => d1.SellId).ToList();

                if (!string.IsNullOrWhiteSpace(model.Status))
                {
                    list = list.Where(x => string.Equals(x.StatusName, model.Status.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
                }

                // Assign to ResponseMessage
                ResponseMessage.SellList = list;


                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("SellDetail")]
        public ExpandoObject SellDetail(Sell model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var Sell = (from d1 in dataContext.Sells
                                //join s1 in dataContext.Shops on d1.ShopId equals s1.ShopId
                                //join s1 in dataContext.Customers on d1.CustomerId equals s1.CustomerId
                            where (model.SellId == d1.SellId)
                            select new
                            {
                                d1.SellId,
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
                                d1.NetAmount,
                                d1.RoundOff,
                                d1.GrandTotal,
                                d1.SellStatus,
                                d1.EmployeeId,
                                CreatedName = dataContext.Employees.Where(x => x.EmployeeId == d1.CreatedBy).First().EmployeeName,
                                SellsName = dataContext.Employees.Where(x => x.EmployeeId == d1.EmployeeId).First().EmployeeName,
                                //d1.ShopId,
                                //s1.ShopName
                            }).First();

                var SellProductList = (from p1 in dataContext.SellProducts
                                       join s1 in dataContext.ProductStocks on p1.ProductStockId equals s1.ProductStockId
                                       join p2 in dataContext.Products on s1.ProductId equals p2.ProductId
                                       join u1 in dataContext.Units on p2.UnitId equals u1.UnitId
                                       join s2 in dataContext.Sizes on s1.SizeId equals s2.SizeId
                                       where (model.SellId == p1.SellId)
                                       select new
                                       {
                                           p1.SellProductId,
                                           p1.SellId,
                                           p1.ProductStockId,
                                           s1.StockCode,
                                           s1.ProductId,
                                           p2.ProductName,
                                           s1.SizeId,
                                           s2.SizeName,
                                           p2.HSNCode,
                                           u1.UnitName,
                                           p1.MRP,
                                           p1.SellingPrice,
                                           p1.Quantity,
                                           AvailableQuantity = s1.Quantity + p1.Quantity,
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
                                           p1.ShopId,
                                           p1.Employee.EmployeeName,
                                           p1.EmployeeId,
                                       }).ToList();

                ResponseMessage.Sell = Sell;
                ResponseMessage.SellProductList = SellProductList;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        public class SaveSellModel
        {
            public Sell Sell { get; set; }
            public List<SellProduct> SellProductList { get; set; }
            public int EmployeeId { get; set; }

        }

        [HttpPost]
        [Route("saveSell")]
        public ExpandoObject SaveSell(SaveSellModel model)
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
                Sell Sell = null;
                if (model.Sell.SellId > 0)
                {
                    Sell = dataContext.Sells.Where(x => x.SellId == model.Sell.SellId).First();
                    //delete datas
                    var RemoveSellProducts = dataContext.SellProducts.Where(x => x.SellId == Sell.SellId && !model.SellProductList.Select(y => y.SellProductId).Contains(x.SellProductId));
                    foreach (var p1 in RemoveSellProducts)
                    {
                        var productStock = dataContext.ProductStocks.First(x => x.ProductStockId == p1.ProductStockId);
                        productStock.Quantity += p1.Quantity;
                        if (productStock.Quantity < 0)
                            throw new Exception("Negative stock !!, Negative stock found while deleting this Sell. Stock Code : " + productStock.StockCode);
                        dataContext.SubmitChanges();
                    }

                    dataContext.SellProducts.DeleteAllOnSubmit(RemoveSellProducts);
                    dataContext.SubmitChanges();

                    Sell.UpdatedBy = model.EmployeeId;
                    Sell.UpdatedDate = DateTime.Now;
                }
                else
                {
                    Sell = new Sell();
                    Sell.CreatedBy = model.EmployeeId;
                    Sell.CreatedDate = DateTime.Now;
                    Sell.InvoiceNo = AppData.GenerateInvoiceCode(dataContext);
                }
                Sell.InvoiceDate = model.Sell.InvoiceDate;
                Sell.CustomerName = model.Sell.CustomerName;
                Sell.MobileNo = model.Sell.MobileNo;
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

                if (Sell.SellId == 0)
                    dataContext.Sells.InsertOnSubmit(Sell);
                dataContext.SubmitChanges();

                model.SellProductList.ForEach(x1 =>
                {
                    decimal newStockQuantity = x1.Quantity;
                    SellProduct SellProduct = null;
                    if (x1.SellProductId == 0)
                    {
                        SellProduct = new SellProduct();
                    }
                    else
                    {
                        SellProduct = dataContext.SellProducts.First(x => x.SellProductId == x1.SellProductId);
                        if (SellProduct.Quantity != x1.Quantity)
                            newStockQuantity = x1.Quantity - SellProduct.Quantity;
                        else
                            newStockQuantity = 0;
                    }
                    SellProduct.SellId = Sell.SellId;
                    SellProduct.ProductStockId = x1.ProductStockId;
                    SellProduct.MRP = x1.MRP;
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
                    SellProduct.ShopId = x1.ShopId;
                    SellProduct.ProductStockId = x1.ProductStockId;

                    // *** NEW: Save the EmployeeId for each product ***
                    if (x1.EmployeeId == null)
                    {
                        throw new Exception("EmployeeId cannot be null");
                    }

                    SellProduct.EmployeeId = x1.EmployeeId;

                    if (SellProduct.SellProductId == 0)
                        dataContext.SellProducts.InsertOnSubmit(SellProduct);
                    dataContext.SubmitChanges();

                    if (newStockQuantity != 0)
                    {
                        ProductStock productStock = dataContext.ProductStocks.First(y => y.ProductStockId == SellProduct.ProductStockId);
                        productStock.Quantity -= newStockQuantity;
                        if (productStock.Quantity < 0)
                        {
                            var product = dataContext.Products.First(y => y.ProductId == productStock.ProductId);
                            throw new Exception("Negative stock !!, Kindely change the quantity of " + product.ProductName + " - " + product.HSNCode);
                        }
                        productStock.UpdatedBy = model.EmployeeId;
                        productStock.UpdatedDate = DateTime.Now;
                        dataContext.SubmitChanges();
                    }
                });

                transaction.Commit();
                IsCompleted = true;
                response.SellId = Sell.SellId;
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

        [HttpPost]
        [Route("deleteSell")]
        public ExpandoObject DeleteSell(Sell model)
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
                var SellProducts = dataContext.SellProducts.Where(x => x.SellId == model.SellId);
                foreach (var p1 in SellProducts)
                {
                    var productStock = dataContext.ProductStocks.First(x => x.ProductStockId == p1.ProductStockId);
                    productStock.Quantity += p1.Quantity;
                    if (productStock.Quantity < 0)
                        throw new Exception("Negative stock !!, Negative stock found while deleting this Sell. Stock Code : " + productStock.StockCode);
                    dataContext.SubmitChanges();
                }

                dataContext.SellProducts.DeleteAllOnSubmit(SellProducts);
                dataContext.SubmitChanges();

                var Sell = dataContext.Sells.Where(x => x.SellId == model.SellId).First();
                dataContext.Sells.DeleteOnSubmit(Sell);
                dataContext.SubmitChanges();
                transaction.Commit();
                IsCompleted = true;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                if (!IsCompleted)
                    transaction.Rollback();
                if (ex.Message.Contains("FK"))
                    response.Message = "This record is in use.so can't delete.";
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


        [HttpPost]
        [Route("getEmployeeSalesReport")]
        public ExpandoObject GetEmployeeSalesReport(EmployeeSalesReportModel model)
        {
            dynamic response = new ExpandoObject();
            try
            {
                using (ShimlaDressDataContext dataContext = new ShimlaDressDataContext())
                {
                    DateTime fromDate = model.FromDate.Date;
                    DateTime toDate = model.ToDate.Date.AddDays(1).AddSeconds(-1);

                    // DEBUG: Check what data exists
                    var totalSellProducts = dataContext.SellProducts.Count();
                    var sellProductsWithEmployeeId = dataContext.SellProducts
                        .Where(sp => sp.EmployeeId == model.EmployeeId)
                        .Count();
                    var sellProductsWithShopId = dataContext.SellProducts
                        .Where(sp => sp.ShopId == model.ShopId)
                        .Count();

                    // Get all SellProducts by this employee - Step by step
                    var employeeSellProducts = (from sp in dataContext.SellProducts
                                                join s in dataContext.Sells on sp.SellId equals s.SellId
                                                where sp.EmployeeId == model.EmployeeId
                                                    && (model.ShopId == 0 || sp.ShopId == model.ShopId)
                                                    && s.InvoiceDate >= fromDate
                                                    && s.InvoiceDate <= toDate
                                                select sp).ToList();


                    // DEBUG INFO - Remove this after testing
                    var debugInfo = new
                    {
                        RequestedFromDate = fromDate.ToString("yyyy-MM-dd"),
                        RequestedToDate = toDate.ToString("yyyy-MM-dd"),
                        RequestedEmployeeId = model.EmployeeId,
                        RequestedShopId = model.ShopId,
                        TotalSellProductsInDB = totalSellProducts,
                        SellProductsWithThisEmployeeId = sellProductsWithEmployeeId,
                        SellProductsWithThisShopId = sellProductsWithShopId,
                        FoundMatchingRecords = employeeSellProducts.Count
                    };

                    if (!employeeSellProducts.Any())
                    {
                        response.Message = "No sales found for the selected criteria";
                        response.Data = null;
                        response.DebugInfo = debugInfo; // This will help you see what's wrong
                        return response;
                    }

                    // Get unique SellIds
                    var sellIds = employeeSellProducts.Select(sp => sp.SellId).Distinct().ToList();

                    // Get employee and shop details
                    var employee = dataContext.Employees.FirstOrDefault(e => e.EmployeeId == model.EmployeeId);
                    var shop = dataContext.Shops.FirstOrDefault(s => s.ShopId == model.ShopId);

                    // ============= SUMMARY CALCULATION =============
                    var totalNoOfSales = sellIds.Count;
                    var totalQuantitySold = employeeSellProducts.Sum(sp => sp.Quantity);
                    var totalSalesAmount = employeeSellProducts.Sum(sp => sp.GrossAmount);
                    var totalDiscountGiven = employeeSellProducts.Sum(sp => sp.DiscountAmount);
                    var totalTaxAmount = employeeSellProducts.Sum(sp =>
                        (sp.CGSTAmount) + (sp.SGSTAmount) + (sp.IGSTAmount));

                    // Get total net amount from unique sells
                    var sells = dataContext.Sells.Where(s => sellIds.Contains(s.SellId)).ToList();
                    var totalNetAmount = sells.Sum(s => s.NetAmount);
                    var totalDuesAmount = sells.Sum(s => s.DuesAmount ?? 0);

                    var summary = new
                    {
                        EmployeeName = employee?.EmployeeName ?? "Unknown",
                        ShopName = shop?.ShopName ?? "Unknown",
                        TotalNoOfSales = totalNoOfSales,
                        TotalQuantitySold = (int)totalQuantitySold,
                        TotalSalesAmount = totalSalesAmount,
                        TotalDiscountGiven = totalDiscountGiven,
                        TotalTaxAmount = totalTaxAmount,
                        TotalNetAmount = totalNetAmount,
                        TotalDuesAmount = totalDuesAmount,
                        AverageSaleValue = totalNoOfSales > 0 ? totalNetAmount / totalNoOfSales : 0
                    };

                    // ============= SELL DETAILS =============
                    var sellDetails = (from s in dataContext.Sells
                                       where sellIds.Contains(s.SellId)
                                       let empProducts = dataContext.SellProducts
                                           .Where(sp => sp.SellId == s.SellId && sp.EmployeeId == model.EmployeeId)
                                       orderby s.InvoiceDate descending
                                       select new
                                       {
                                           s.SellId,
                                           s.InvoiceNo,
                                           s.InvoiceDate,
                                           s.CustomerName,
                                           s.MobileNo,
                                           s.TotalAmount,
                                           s.DiscountAmount,
                                           s.NetAmount,
                                           s.GrandTotal,
                                           DuesAmount = s.DuesAmount ?? 0,
                                           SellStatus = s.SellStatus,
                                           TotalItems = empProducts.Count(),
                                           TotalQuantity = empProducts.Sum(sp => sp.Quantity),
                                           EmployeeSalesAmount = empProducts.Sum(sp => sp.GrossAmount)
                                       }).ToList();

                    // ============= PRODUCT-WISE SALES =============
                    var productWiseSales = (from sp in employeeSellProducts
                                            join ps in dataContext.ProductStocks
                                                on sp.ProductStockId equals ps.ProductStockId
                                            join p in dataContext.Products
                                                on ps.ProductId equals p.ProductId
                                            group sp by new { p.ProductId, p.ProductName, p.HSNCode } into g
                                            orderby g.Sum(x => x.GrossAmount) descending
                                            select new
                                            {
                                                g.Key.ProductId,
                                                g.Key.ProductName,
                                                HSNCode = g.Key.HSNCode ?? "",
                                                TotalQuantitySold = (int)g.Sum(x => x.Quantity),
                                                TotalSalesAmount = g.Sum(x => x.GrossAmount),
                                                TotalDiscountAmount = g.Sum(x => x.DiscountAmount),
                                                TotalTaxAmount = g.Sum(x => (x.CGSTAmount) + (x.SGSTAmount) + (x.IGSTAmount)),
                                                AverageSellingPrice = g.Average(x => x.SellingPrice)
                                            }).ToList();

                    // ============= DAILY-WISE SALES =============
                    var dailyWiseSales = (from sp in employeeSellProducts
                                          join s in dataContext.Sells on sp.SellId equals s.SellId
                                          group new { sp, s } by s.InvoiceDate.Date into g
                                          orderby g.Key
                                          select new
                                          {
                                              SaleDate = g.Key,
                                              NoOfSales = g.Select(x => x.s.SellId).Distinct().Count(),
                                              TotalQuantity = (int)g.Sum(x => x.sp.Quantity),
                                              TotalAmount = g.Sum(x => x.sp.GrossAmount),
                                              NetAmount = g.Select(x => x.s).Distinct().Sum(s => s.NetAmount)
                                          }).ToList();

                    var categoryWiseSales = (from sp in employeeSellProducts
                                             join ps in dataContext.ProductStocks
                                                 on sp.ProductStockId equals ps.ProductStockId
                                             join p in dataContext.Products
                                                 on ps.ProductId equals p.ProductId
                                             join c in dataContext.Categories
                                                 on p.CategoryId equals c.CategoryId into categoryJoin
                                             from c in categoryJoin.DefaultIfEmpty()
                                             group sp by new
                                             {
                                                 CategoryId = c != null ? c.CategoryId : 0,
                                                 CategoryName = c != null ? c.CategoryName : "Uncategorized"
                                             } into g
                                             orderby g.Sum(x => x.GrossAmount) descending
                                             select new
                                             {
                                                 g.Key.CategoryId,
                                                 g.Key.CategoryName,
                                                 TotalQuantity = (int)g.Sum(x => x.Quantity),
                                                 TotalAmount = g.Sum(x => x.GrossAmount),
                                                 NoOfProducts = g.Select(x => x.ProductStockId).Distinct().Count()
                                             }).ToList();

                    var reportData = new
                    {
                        Summary = summary,
                        SellDetails = sellDetails,
                        ProductWiseSales = productWiseSales,
                        DailyWiseSales = dailyWiseSales,
                        CategoryWiseSales = categoryWiseSales
                    };

                    response.Data = reportData;
                    response.Message = ConstantData.SuccessMessage;
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Data = null;
                response.ErrorDetails = ex.StackTrace;
            }
            return response;
        }


        [HttpPost]
        [Route("getUnifiedEmployeeSalesReport")]
        public ExpandoObject GetUnifiedEmployeeSalesReport(EmployeeSalesReportModel model)
        {
            dynamic response = new ExpandoObject();
            try
            {
                using (ShimlaDressDataContext dataContext = new ShimlaDressDataContext())
                {
                    DateTime fromDate = model.FromDate.Date;
                    DateTime toDate = model.ToDate.Date.AddDays(1).AddSeconds(-1);

                    #region NORMAL SELL
                    var normalSellProducts = (
                        from sp in dataContext.SellProducts
                        join s in dataContext.Sells on sp.SellId equals s.SellId
                        where
                            (model.EmployeeId == 0 || sp.EmployeeId == model.EmployeeId)
                            && (model.ShopId == 0 || sp.ShopId == model.ShopId)
                            && s.InvoiceDate >= fromDate
                            && s.InvoiceDate <= toDate
                        select new
                        {
                            SellType = "Normal",
                            SellId = sp.SellId,
                            InvoiceNo = s.InvoiceNo,
                            InvoiceDate = s.InvoiceDate,
                            CustomerName = s.CustomerName,
                            MobileNo = s.MobileNo,
                            EmployeeId = sp.EmployeeId,
                            ShopId = sp.ShopId,
                            ProductStockId = sp.ProductStockId,
                            Quantity = sp.Quantity,
                            SellingPrice = sp.SellingPrice,
                            GrossAmount = sp.GrossAmount,
                            DiscountAmount = sp.DiscountAmount,
                            TaxableAmount = sp.TaxableAmount,
                            CGSTAmount = sp.CGSTAmount,
                            SGSTAmount = sp.SGSTAmount,
                            IGSTAmount = sp.IGSTAmount,
                            NetAmount = s.NetAmount,
                            DuesAmount = s.DuesAmount ?? 0,
                            SellStatus = s.SellStatus
                        }).ToList();
                    #endregion

                    #region DIRECT SELL
                    var directSellProducts = (
                        from dsp in dataContext.DirectSellProducts
                        join ds in dataContext.DirectSells on dsp.DirectSellId equals ds.DirectSellId
                        where
                            (model.EmployeeId == 0 || dsp.EmployeeId == model.EmployeeId)
                            && ds.InvoiceDate >= fromDate
                            && ds.InvoiceDate <= toDate
                        select new
                        {
                            SellType = "Direct",
                            SellId = dsp.DirectSellId,
                            InvoiceNo = ds.InvoiceNo,
                            InvoiceDate = ds.InvoiceDate,
                            CustomerName = ds.CustomerName,
                            MobileNo = ds.MobileNo,
                            EmployeeId = dsp.EmployeeId,
                            ShopId = (int?)0,
                            ProductStockId = 0,
                            Quantity = dsp.Quantity,
                            SellingPrice = dsp.SellingPrice,
                            GrossAmount = dsp.GrossAmount,
                            DiscountAmount = dsp.DiscountAmount,
                            TaxableAmount = dsp.TaxableAmount,
                            CGSTAmount = dsp.CGSTAmount,
                            SGSTAmount = dsp.SGSTAmount,
                            IGSTAmount = dsp.IGSTAmount,
                            NetAmount = ds.NetAmount,
                            DuesAmount = ds.DuesAmount ?? 0,
                            SellStatus = ds.SellStatus
                        }).ToList();
                    #endregion

                    var allSellProducts = normalSellProducts
                                            .Concat(directSellProducts)
                                            .ToList();

                    if (!allSellProducts.Any())
                    {
                        response.Message = "No sales found";
                        response.Data = null;
                        return response;
                    }

                    #region SUMMARY
                    var uniqueSales = allSellProducts
                        .Select(x => new { x.SellId, x.SellType })
                        .Distinct()
                        .ToList();

                    var summary = new
                    {
                        TotalNoOfSales = uniqueSales.Count,
                        NormalSellCount = uniqueSales.Count(x => x.SellType == "Normal"),
                        DirectSellCount = uniqueSales.Count(x => x.SellType == "Direct"),
                        TotalQuantitySold = (int)allSellProducts.Sum(x => x.Quantity),
                        TotalSalesAmount = allSellProducts.Sum(x => x.GrossAmount),
                        TotalDiscountGiven = allSellProducts.Sum(x => x.DiscountAmount),
                        TotalTaxAmount = allSellProducts.Sum(x => x.CGSTAmount + x.SGSTAmount + x.IGSTAmount),
                        TotalNetAmount = allSellProducts.Sum(x => x.GrossAmount),   
                        //TotalNetAmount = uniqueSales.Sum(x =>
                        //    allSellProducts.First(p => p.SellId == x.SellId && p.SellType == x.SellType).NetAmount), changes
                        TotalDuesAmount = uniqueSales.Sum(x =>
                            allSellProducts.First(p => p.SellId == x.SellId && p.SellType == x.SellType).DuesAmount)
                    };
                    #endregion

                    #region SELL DETAILS
                    var sellDetails = allSellProducts
                        .GroupBy(x => new
                        {
                            x.SellId,
                            x.SellType,
                            x.InvoiceNo,
                            x.InvoiceDate,
                            x.CustomerName,
                            x.MobileNo,
                            x.NetAmount,
                            x.DuesAmount,
                            x.SellStatus
                        })
                        .Select(g => new
                        {
                            g.Key.SellType,
                            g.Key.SellId,
                            g.Key.InvoiceNo,
                            g.Key.InvoiceDate,
                            g.Key.CustomerName,
                            g.Key.MobileNo,
                            TotalItems = g.Count(),
                            TotalQuantity = (int)g.Sum(x => x.Quantity),
                            TotalAmount = g.Sum(x => x.GrossAmount),
                            DiscountAmount = g.Sum(x => x.DiscountAmount),
                            NetAmount = g.Key.NetAmount,
                            DuesAmount = g.Key.DuesAmount,
                            SellStatus = g.Key.SellStatus
                        })
                        .OrderByDescending(x => x.InvoiceDate)
                        .ToList();
                    #endregion

                    #region SELL TYPE BREAKDOWN
                    var sellTypeBreakdown = allSellProducts
                        .GroupBy(x => x.SellType)
                        .Select(g => new
                        {
                            SellType = g.Key,
                            TotalSales = g.Select(x => x.SellId).Distinct().Count(),
                            TotalQuantity = (int)g.Sum(x => x.Quantity),
                            TotalAmount = g.Sum(x => x.GrossAmount),
                            TotalDiscount = g.Sum(x => x.DiscountAmount),
                            NetAmount = g
                                .GroupBy(x => x.SellId)
                                .Select(x => x.First().NetAmount)
                                .Sum()
                        })
                        .ToList();
                    #endregion

                    #region DAILY WISE
                    var dailyWiseSales = allSellProducts
                        .GroupBy(x => x.InvoiceDate.Date)
                        .Select(g => new
                        {
                            SaleDate = g.Key,
                            NoOfSales = g.Select(x => new { x.SellId, x.SellType }).Distinct().Count(),
                            NormalSales = g.Where(x => x.SellType == "Normal")
                                           .Select(x => x.SellId).Distinct().Count(),
                            DirectSales = g.Where(x => x.SellType == "Direct")
                                           .Select(x => x.SellId).Distinct().Count(),
                            TotalQuantity = (int)g.Sum(x => x.Quantity),
                            TotalAmount = g.Sum(x => x.GrossAmount),
                            NetAmount = g
                                .GroupBy(x => new { x.SellId, x.SellType })
                                .Select(x => x.First().NetAmount)
                                .Sum()
                        })
                        .OrderBy(x => x.SaleDate)
                        .ToList();
                    #endregion

                    var categoryWiseSales = (
    from sp in normalSellProducts
    join ps in dataContext.ProductStocks on sp.ProductStockId equals ps.ProductStockId
    join p in dataContext.Products on ps.ProductId equals p.ProductId
    join c in dataContext.Categories on p.CategoryId equals c.CategoryId into cj
    from c in cj.DefaultIfEmpty()
    group sp by new
    {
        CategoryId = c != null ? c.CategoryId : 0,
        CategoryName = c != null ? c.CategoryName : "Uncategorized"
    } into g
    orderby g.Sum(x => x.GrossAmount) descending
    select new
    {
        g.Key.CategoryId,
        g.Key.CategoryName,
        NoOfProducts = g.Select(x => x.ProductStockId).Distinct().Count(),
        TotalQuantity = (int)g.Sum(x => x.Quantity),
        TotalAmount = g.Sum(x => x.GrossAmount)
    }
).ToList();


                    var productWiseSales = (
    from sp in normalSellProducts
    join ps in dataContext.ProductStocks on sp.ProductStockId equals ps.ProductStockId
    join p in dataContext.Products on ps.ProductId equals p.ProductId
    group sp by new
    {
        p.ProductId,
        p.ProductName,
        p.HSNCode
    } into g
    orderby g.Sum(x => x.GrossAmount) descending
    select new
    {
        g.Key.ProductId,
        g.Key.ProductName,
        HSNCode = g.Key.HSNCode ?? "",
        TotalQuantitySold = (int)g.Sum(x => x.Quantity),
        TotalSalesAmount = g.Sum(x => x.GrossAmount),
        TotalDiscountAmount = g.Sum(x => x.DiscountAmount),
        TotalTaxAmount = g.Sum(x => x.CGSTAmount + x.SGSTAmount + x.IGSTAmount)
    }
).ToList();


                    var directSellProductDetails = (
    from dsp in dataContext.DirectSellProducts
    join ds in dataContext.DirectSells on dsp.DirectSellId equals ds.DirectSellId
    where
        (model.EmployeeId == 0 || dsp.EmployeeId == model.EmployeeId)
        && ds.InvoiceDate >= fromDate
        && ds.InvoiceDate <= toDate
    group dsp by new
    {
        dsp.ProductName
    } into g
    orderby g.Sum(x => x.GrossAmount) descending
    select new
    {
        ProductName = g.Key.ProductName,
        TotalQuantitySold = (int)g.Sum(x => x.Quantity),
        TotalSalesAmount = g.Sum(x => x.GrossAmount),
        TotalDiscountAmount = g.Sum(x => x.DiscountAmount),
        TotalTaxAmount = g.Sum(x => x.CGSTAmount + x.SGSTAmount + x.IGSTAmount)
    }
).ToList();


                    response.Data = new
                    {
                        Summary = summary,
                        SellDetails = sellDetails,
                        SellTypeBreakdown = sellTypeBreakdown,
                        DailyWiseSales = dailyWiseSales,
                        ProductWiseSales = productWiseSales,
                        CategoryWiseSales = categoryWiseSales,
                        DirectSellProductDetails = directSellProductDetails
                    };


                    

                    response.Message = ConstantData.SuccessMessage;
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.ErrorDetails = ex.StackTrace;
                response.Data = null;
            }

            return response;
        }



        [HttpPost]
        [Route("getShopWiseEmployeeSalesReport")]
        public ExpandoObject GetShopWiseEmployeeSalesReport(EmployeeSalesReportModel model)
        {
            dynamic response = new ExpandoObject();

            try
            {
                using (ShimlaDressDataContext dataContext = new ShimlaDressDataContext())
                {
                    DateTime fromDate = model.FromDate.Date;
                    DateTime toDate = model.ToDate.Date.AddDays(1).AddSeconds(-1);

                    #region NORMAL SELL
                    var normalSellProducts = (
                              from sp in dataContext.SellProducts
                              join s in dataContext.Sells on sp.SellId equals s.SellId

                              join e in dataContext.Employees
                                  on sp.EmployeeId equals e.EmployeeId into empJoin
                              from e in empJoin.DefaultIfEmpty()

                              where
                                 (model.ShopId == 0 || dataContext.Employees
                                .Where(emp => emp.EmployeeId == s.CreatedBy)
                                .Select(emp => emp.ShopId)
                                .FirstOrDefault() == model.ShopId)
                                  && s.InvoiceDate >= fromDate
                                  && s.InvoiceDate <= toDate

                              select new
                              {
                                  SellType = "Normal",
                                  SellId = sp.SellId,
                                  InvoiceNo = s.InvoiceNo,
                                  InvoiceDate = s.InvoiceDate,
                                  CustomerName = s.CustomerName,
                                  MobileNo = s.MobileNo,

                                  EmployeeId = sp.EmployeeId,
                                  EmployeeName = e != null ? e.EmployeeName : "Unknown Employee",   // ✅ FIX

                                  ShopId = sp.ShopId,
                                  Quantity = sp.Quantity,
                                  SellingPrice = sp.SellingPrice,
                                  GrossAmount = sp.GrossAmount,
                                  DiscountAmount = sp.DiscountAmount,
                                  TaxableAmount = sp.TaxableAmount,
                                  CGSTAmount = sp.CGSTAmount,
                                  SGSTAmount = sp.SGSTAmount,
                                  IGSTAmount = sp.IGSTAmount,
                                  NetAmount = s.NetAmount,
                                  DuesAmount = s.DuesAmount ?? 0,
                                  SellStatus = s.SellStatus
                              }).ToList();

                    #endregion

                    #region DIRECT SELL
                    var directSellProducts = (
                                 from dsp in dataContext.DirectSellProducts
                                 join ds in dataContext.DirectSells on dsp.DirectSellId equals ds.DirectSellId

                                 join e in dataContext.Employees
                                     on dsp.EmployeeId equals e.EmployeeId into empJoin
                                 from e in empJoin.DefaultIfEmpty()

                                 where
                                     ds.InvoiceDate >= fromDate
                                     && ds.InvoiceDate <= toDate
                                     && (model.ShopId == 0 || (e != null && e.ShopId == model.ShopId))

                                 select new
                                 {
                                     SellType = "Direct",
                                     SellId = dsp.DirectSellId,
                                     InvoiceNo = ds.InvoiceNo,
                                     InvoiceDate = ds.InvoiceDate,
                                     CustomerName = ds.CustomerName,
                                     MobileNo = ds.MobileNo,

                                     EmployeeId = dsp.EmployeeId,
                                     EmployeeName = e != null ? e.EmployeeName : "Unknown Employee",   // ✅ FIX

                                     ShopId = (int?)0,
                                     Quantity = dsp.Quantity,
                                     SellingPrice = dsp.SellingPrice,
                                     GrossAmount = dsp.GrossAmount,
                                     DiscountAmount = dsp.DiscountAmount,
                                     TaxableAmount = dsp.TaxableAmount,
                                     CGSTAmount = dsp.CGSTAmount,
                                     SGSTAmount = dsp.SGSTAmount,
                                     IGSTAmount = dsp.IGSTAmount,
                                     NetAmount = ds.NetAmount,
                                     DuesAmount = ds.DuesAmount ?? 0,
                                     SellStatus = ds.SellStatus
                                 }).ToList();

                    #endregion

                    var allSellProducts = normalSellProducts
                                            .Concat(directSellProducts)
                                            .ToList();

                    if (!allSellProducts.Any())
                    {
                        response.Message = "No sales found";
                        response.Data = null;
                        return response;
                    }

                    // Group by Employee
                    var employeeWiseReports = allSellProducts
                        .GroupBy(x => new { x.EmployeeId, x.EmployeeName })
                        .Select(empGroup =>
                        {
                            var empSales = empGroup.ToList();

                            var uniqueSales = empSales
                                .Select(x => new { x.SellId, x.SellType })
                                .Distinct()
                                .ToList();

                            // Summary for this employee
                            var summary = new
                            {
                                EmployeeId = empGroup.Key.EmployeeId,
                                EmployeeName = empGroup.Key.EmployeeName,
                                ShopName = model.ShopId > 0
                                            ? dataContext.Shops.FirstOrDefault(s => s.ShopId == model.ShopId)?.ShopName
                                            : "All Shops",
                                TotalNoOfSales = uniqueSales.Count,
                                NormalSellCount = uniqueSales.Count(x => x.SellType == "Normal"),
                                DirectSellCount = uniqueSales.Count(x => x.SellType == "Direct"),
                                TotalQuantitySold = (int)empSales.Sum(x => x.Quantity),
                                TotalSalesAmount = empSales.Sum(x => x.GrossAmount),
                                TotalDiscountGiven = empSales.Sum(x => x.DiscountAmount),
                                TotalTaxAmount = empSales.Sum(x => x.CGSTAmount + x.SGSTAmount + x.IGSTAmount),
                                TotalNetAmount = empSales.Sum(x => x.GrossAmount),
                                TotalTaxableAmount = empSales.Sum(x => x.TaxableAmount),
                                //TotalSellingPrice = allSellProducts.Sum(x => x.SellingPrice * x.Quantity),  // ← ADD THIS LINE
                                TotalSellingPrice = empSales.Sum(x => x.SellingPrice * x.Quantity),
                                TotalDuesAmount = uniqueSales.Sum(x =>
                                    empSales.First(p => p.SellId == x.SellId && p.SellType == x.SellType).DuesAmount),
                                AverageSaleValue = uniqueSales.Count > 0
                                            ? uniqueSales.Sum(x => empSales.First(p => p.SellId == x.SellId && p.SellType == x.SellType).NetAmount) / uniqueSales.Count
                                            : 0
                            };

                            // Sell Type Breakdown
                            var sellTypeBreakdown = empSales
                                        .GroupBy(x => x.SellType)
                                        .Select(g => new
                                        {
                                            SellType = g.Key,
                                            TotalSales = g.Select(x => x.SellId).Distinct().Count(),
                                            TotalQuantity = (int)g.Sum(x => x.Quantity),
                                            TotalAmount = g.Sum(x => x.GrossAmount),
                                            TotalDiscount = g.Sum(x => x.DiscountAmount),
                                            NetAmount = g.GroupBy(x => x.SellId).Select(x => x.First().NetAmount).Sum()
                                        })
                                        .ToList();

                            return new
                            {
                                Summary = summary,
                                SellTypeBreakdown = sellTypeBreakdown
                            };
                        })
                        .OrderByDescending(x => x.Summary.TotalNetAmount)
                        .ToList();

                    // Overall Shop Summary
                    var uniqueAllSales = allSellProducts
                        .Select(x => new { x.SellId, x.SellType })
                        .Distinct()
                        .ToList();

                    var normalTaxableAmount = dataContext.SellProducts
                        .Where(sp =>
                            sp.Sell.InvoiceDate >= fromDate &&
                            sp.Sell.InvoiceDate <= toDate &&
                            (
                                model.ShopId == 0
                                || dataContext.Employees
                                    .Where(emp => emp.EmployeeId == sp.Sell.CreatedBy)
                                    .Select(emp => emp.ShopId)
                                    .FirstOrDefault() == model.ShopId
                            )
                        )
                        .Sum(sp => (decimal?)sp.TaxableAmount) ?? 0;


                    var directTaxableAmount = dataContext.DirectSellProducts
                        .Where(dsp =>
                            dsp.DirectSell.InvoiceDate >= fromDate &&
                            dsp.DirectSell.InvoiceDate <= toDate &&
                            (
                                model.ShopId == 0
                                || dataContext.Employees
                                    .Where(emp => emp.EmployeeId == dsp.DirectSell.CreatedBy)
                                    .Select(emp => emp.ShopId)
                                    .FirstOrDefault() == model.ShopId
                            )
                        )
                        .Sum(dsp => (decimal?)dsp.TaxableAmount) ?? 0;




                    var normalSellingPrice = dataContext.SellProducts
       .Where(sp =>
           sp.Sell.InvoiceDate >= fromDate &&
           sp.Sell.InvoiceDate <= toDate &&
           (
               model.ShopId == 0
               || dataContext.Employees
                   .Where(emp => emp.EmployeeId == sp.Sell.CreatedBy)
                   .Select(emp => emp.ShopId)
                   .FirstOrDefault() == model.ShopId
           )
       )
       .Sum(sp => (decimal?)(sp.SellingPrice * sp.Quantity)) ?? 0;


                    var directSellingPrice = dataContext.DirectSellProducts
    .Where(dsp =>
        dsp.DirectSell.InvoiceDate >= fromDate &&
        dsp.DirectSell.InvoiceDate <= toDate &&
        (
            model.ShopId == 0
            || dataContext.Employees
                .Where(emp => emp.EmployeeId == dsp.DirectSell.CreatedBy)
                .Select(emp => emp.ShopId)
                .FirstOrDefault() == model.ShopId
        )
    )
    .Sum(dsp => (decimal?)(dsp.SellingPrice * dsp.Quantity)) ?? 0;




                    var normalNetAmount = dataContext.Sells
                        .Where(s =>
                            s.InvoiceDate >= fromDate &&
                            s.InvoiceDate <= toDate &&
                            (model.ShopId == 0 || dataContext.Employees
                                .Where(e => e.EmployeeId == s.CreatedBy)
                                .Select(e => e.ShopId)
                                .FirstOrDefault() == model.ShopId)
                        )
                        .Sum(s => (decimal?)s.NetAmount) ?? 0;
                    var directNetAmount = dataContext.DirectSells
                        .Where(ds =>
                            ds.InvoiceDate >= fromDate &&
                            ds.InvoiceDate <= toDate &&
                            (model.ShopId == 0 || dataContext.Employees
                                .Where(e => e.EmployeeId == ds.CreatedBy)
                                .Select(e => e.ShopId)
                                .FirstOrDefault() == model.ShopId)
                        )
                        .Sum(ds => (decimal?)ds.NetAmount) ?? 0;



                    var shopSummary = new
                    {
                        ShopName = model.ShopId > 0
                            ? dataContext.Shops.FirstOrDefault(s => s.ShopId == model.ShopId)?.ShopName
                            : "All Shops",
                        TotalEmployees = employeeWiseReports.Count,
                        TotalNoOfSales = uniqueAllSales.Count,
                        NormalSellCount = uniqueAllSales.Count(x => x.SellType == "Normal"),
                        DirectSellCount = uniqueAllSales.Count(x => x.SellType == "Direct"),
                        TotalQuantitySold = (int)allSellProducts.Sum(x => x.Quantity),
                        TotalSalesAmount = allSellProducts.Sum(x => x.GrossAmount),
                        TotalDiscountGiven = allSellProducts.Sum(x => x.DiscountAmount),
                        TotalTaxAmount = allSellProducts.Sum(x => x.CGSTAmount + x.SGSTAmount + x.IGSTAmount),
                        TotalNetAmount = normalNetAmount + directNetAmount,
                        TotalSellingPrice = normalSellingPrice + directSellingPrice,   // ✅ ADDED
                        TotalTaxableAmount = normalTaxableAmount + directTaxableAmount,   // ✅ ADDED
                        TotalDuesAmount = uniqueAllSales.Sum(x =>
                            allSellProducts.First(p => p.SellId == x.SellId && p.SellType == x.SellType).DuesAmount)
                    };

                    response.Data = new
                    {
                        ShopSummary = shopSummary,
                        EmployeeWiseReports = employeeWiseReports
                    };

                    response.Message = ConstantData.SuccessMessage;
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.ErrorDetails = ex.StackTrace;
                response.Data = null;
            }

            return response;
        }

        public class EmployeeSalesReportModel
        {
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public int ShopId { get; set; }
            public int EmployeeId { get; set; }
        }
    }
}
