using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Dynamic;
using ShivTextile.Models;
using Shiv;
using System.Data.Common;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/returnProduct")]
    public class ReturnProductController : ApiController
    {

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
        [Route("SellReturnList")]
        public ExpandoObject SellReturnList(SellDateModel model)
        {
            dynamic response = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

                var list = (from s1 in dataContext.ReturnProducts
                            join i1 in dataContext.SellProducts on s1.SellProductId equals i1.SellProductId
                            join s2 in dataContext.Sells on s1.SellId equals s2.SellId
                            join s in dataContext.Sells on s1.NewSellId equals s.SellId
                            join p in dataContext.ProductStocks on s1.ProductStockId equals p.ProductStockId
                            join p1 in dataContext.Products on p.ProductId equals p1.ProductId
                            where s1.ReturnDate.Date >= model.FromDate.Date
                            && s1.ReturnDate.Date <= model.ToDate.Date
                            && (model.EmployeeId == 0 || model.EmployeeId == s1.ReturnBy)
                            && (model.ShopId == 0 || model.ShopId == dataContext.Employees.First(e => e.EmployeeId == s1.ReturnBy).ShopId)
                            select new
                            {
                                s.SellId,
                                ReturnSellId = s2.SellId,
                                s.InvoiceNo,
                                s.InvoiceDate,
                                s.CustomerName,
                                s.MobileNo,
                                OldInvoiceNo = s2.InvoiceNo,
                                SellAmount = s.NetAmount,
                                s1.DiscountAmount,
                                s1.CGSTAmount,
                                s1.SGSTAmount,
                                s1.IGSTAmount,
                                p1.ProductName,
                                s1.MRP,
                                s1.SellingPrice,
                                Quantity = s1.ReturnQuantity,
                                s1.DiscountPercentage,
                                s1.TaxableAmount,
                                s1.GSTPercentage,
                                s1.GrossAmount,
                                s1.ReturnBy,
                                ReturnByName = dataContext.Employees.Where(x => x.EmployeeId == s1.ReturnBy).FirstOrDefault().EmployeeName,
                                s1.ReturnDate
                            }).ToList();
                response.SellReturnList = list;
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
            public Sell Sell { get; set; }
            public List<SellProduct> SellProductList { get; set; }
            public int EmployeeId { get; set; }
            public List<ReturnProduct> returns { get; set; }
            public decimal Quantity { get; set; }

        }

        [HttpPost]
        [Route("SaveNewSellItem")]
        public ExpandoObject SaveNewSellItem(SaveSellModel model)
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
                    //var RemoveSellProducts = dataContext.SellProducts.Where(x => x.SellId == Sell.SellId && !model.SellProductList.Select(y => y.SellProductId).Contains(x.SellProductId));
                    //foreach (var p1 in RemoveSellProducts)
                    //{
                    //    var productStock = dataContext.ProductStocks.First(x => x.ProductStockId == p1.ProductStockId);
                    //    productStock.Quantity += p1.Quantity;
                    //    if (productStock.Quantity < 0)
                    //        throw new Exception("Negative stock !!, Negative stock found while deleting this Sell. Stock Code : " + productStock.StockCode);
                    //    dataContext.SubmitChanges();
                    //}

                    //dataContext.SellProducts.DeleteAllOnSubmit(RemoveSellProducts);
                    //dataContext.SubmitChanges();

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
                Sell.InvoiceDate = DateTime.Now;
                Sell.CustomerName = dataContext.Sells.Where(x => x.SellId == model.returns.First().SellId).First().CustomerName;
                Sell.MobileNo = dataContext.Sells.Where(x => x.SellId == model.returns.First().SellId).First().MobileNo;
                Sell.TotalAmount = model.Sell.TotalAmount;
                Sell.DiscountAmount = model.Sell.DiscountAmount;
                Sell.TaxableAmount = model.Sell.TaxableAmount;
                Sell.CGSTAmount = model.Sell.CGSTAmount;
                Sell.SGSTAmount = model.Sell.SGSTAmount;
                Sell.IGSTAmount = model.Sell.IGSTAmount;
                Sell.NetAmount = model.Sell.NetAmount;
                Sell.RoundOff = model.Sell.RoundOff;
                Sell.GrandTotal = model.Sell.GrandTotal;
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
                    SellProduct.ShopId = x1.ShopId;
                    SellProduct.UpdatedBy = model.EmployeeId;
                    SellProduct.UpdatedDate = DateTime.Now;
                    SellProduct.SellingStatus = 1;
                    SellProduct.ProductStockId = x1.ProductStockId;

                    if (x1.EmployeeId == null)
                    {
                        throw new Exception("User Employee cannot be null");
                    }

                    SellProduct.EmployeeId = x1.EmployeeId;

                    if (SellProduct.SellProductId == 0)
                        dataContext.SellProducts.InsertOnSubmit(SellProduct);
                    dataContext.SubmitChanges();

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


                });

                foreach (var list in model.returns)
                {
                    ReturnProduct product = null;
                    if (list.ReturnProductId > 0)
                    {
                        product = dataContext.ReturnProducts.Where(x => x.ReturnProductId == list.ReturnProductId).First();

                    }

                    if (list.ReturnProductId == 0)
                    {
                        product = new ReturnProduct();
                        product.SellId = list.SellId;
                        product.SellProductId = list.SellProductId;
                        product.ProductStockId = list.ProductStockId;
                        product.ReturnQuantity = model.returns.First().ReturnQuantity;
                        product.MRP = list.MRP;
                        product.SellingPrice = list.SellingPrice;
                        product.SoldQuantity = model.Quantity;
                        product.DiscountPercentage = list.DiscountPercentage;
                        product.DiscountAmount = list.DiscountAmount;
                        product.BasicAmount = list.BasicAmount;
                        product.TaxableAmount = list.TaxableAmount;
                        product.GSTPercentage = list.GSTPercentage;
                        product.CGSTAmount = list.CGSTAmount;
                        product.SGSTAmount = list.SGSTAmount;
                        product.IGSTAmount = list.IGSTAmount;
                        product.GrossAmount = list.GrossAmount;
                        product.ReturnDate = DateTime.Now;
                        product.ReturnBy = model.EmployeeId;
                        product.NewSellId = Sell.SellId;
                        dataContext.ReturnProducts.InsertOnSubmit(product);
                        dataContext.SubmitChanges();

                        if (list.SellProductId > 0)
                        {
                            var SoldItem = dataContext.SellProducts.Where(x => x.SellProductId == list.SellProductId).First();
                            SoldItem.SellingStatus = 2;
                            dataContext.SubmitChanges();
                        }

                        var returnProductStock = dataContext.SellProducts.Where(x => x.SellProductId == product.SellProductId).First().ProductStockId;
                        //var returnProductStock = dataContext.ProductStocks.Where(x=>x.ProductStockId == sellProductStock)
                        if (returnProductStock > 0)
                        {
                            var Updateproduct = dataContext.ProductStocks.Where(x => x.ProductStockId == returnProductStock).First();
                            Updateproduct.Quantity = Updateproduct.Quantity + product.ReturnQuantity;
                            dataContext.SubmitChanges();
                        }
                    }
                }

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

        public class ReturnProductModel
        {
            public List<ReturnProduct> returns { get; set; }
            public int EmployeeId { get; set; }
            public decimal Quantity { get; set; }
        }

        [HttpPost]
        [Route("SaveReturnProduct")]
        public ExpandoObject SaveReturnProduct(SaveSellModel model)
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
                Sell.InvoiceDate = DateTime.Now;
                Sell.CustomerName = dataContext.Sells.Where(x => x.SellId == model.returns.First().SellId).First().CustomerName;
                Sell.MobileNo = dataContext.Sells.Where(x => x.SellId == model.returns.First().SellId).First().MobileNo;
                Sell.TotalAmount = model.Sell.TotalAmount;
                Sell.DiscountAmount = model.Sell.DiscountAmount;
                Sell.TaxableAmount = model.Sell.TaxableAmount;
                Sell.CGSTAmount = model.Sell.CGSTAmount;
                Sell.SGSTAmount = model.Sell.SGSTAmount;
                Sell.IGSTAmount = model.Sell.IGSTAmount;
                Sell.NetAmount = model.Sell.NetAmount;
                Sell.RoundOff = model.Sell.RoundOff;
                Sell.GrandTotal = model.Sell.GrandTotal;
                Sell.SellStatus = model.Sell.SellStatus;
                Sell.EmployeeId = model.Sell.EmployeeId;

                if (Sell.SellId == 0)
                    dataContext.Sells.InsertOnSubmit(Sell);
                dataContext.SubmitChanges();

                foreach (var list in model.returns)
                {
                    ReturnProduct product = null;
                    if (list.ReturnProductId > 0)
                    {
                        product = dataContext.ReturnProducts.Where(x => x.ReturnProductId == list.ReturnProductId).First();

                    }

                    if (list.ReturnProductId == 0)
                    {
                        product = new ReturnProduct();
                        product.SellId = list.SellId;
                        product.SellProductId = list.SellProductId;
                        product.ProductStockId = list.ProductStockId;
                        product.ReturnQuantity = model.returns.First().ReturnQuantity;
                        product.MRP = list.MRP;
                        product.SellingPrice = list.SellingPrice;
                        product.SoldQuantity = model.Quantity;
                        product.DiscountPercentage = list.DiscountPercentage;
                        product.DiscountAmount = list.DiscountAmount;
                        product.BasicAmount = list.BasicAmount;
                        product.TaxableAmount = list.TaxableAmount;
                        product.GSTPercentage = list.GSTPercentage;
                        product.CGSTAmount = list.CGSTAmount;
                        product.SGSTAmount = list.SGSTAmount;
                        product.IGSTAmount = list.IGSTAmount;
                        product.GrossAmount = list.GrossAmount;
                        product.ReturnDate = DateTime.Now;
                        product.ReturnBy = model.EmployeeId;
                        product.NewSellId = Sell.SellId;
                        dataContext.ReturnProducts.InsertOnSubmit(product);
                        dataContext.SubmitChanges();

                        if (list.SellProductId > 0)
                        {
                            var SoldItem = dataContext.SellProducts.Where(x => x.SellProductId == list.SellProductId).First();
                            SoldItem.SellingStatus = 2;
                            dataContext.SubmitChanges();
                        }

                        var returnProductStock = dataContext.SellProducts.Where(x => x.SellProductId == product.SellProductId).First().ProductStockId;
                        if (returnProductStock > 0)
                        {
                            var Updateproduct = dataContext.ProductStocks.Where(x => x.ProductStockId == returnProductStock).First();
                            Updateproduct.Quantity = Updateproduct.Quantity + product.ReturnQuantity;
                            dataContext.SubmitChanges();
                        }
                    }
                }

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

        //[HttpPost]
        //[Route("SaveReturnProduct")]
        //public ExpandoObject SaveReturnProduct(SellProduct sellProduct)
        //{
        //    dynamic response = new ExpandoObject();
        //    DbTransaction transaction = null;
        //    ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

        //    try
        //    {
        //        dataContext.Connection.Open();
        //        transaction = dataContext.Connection.BeginTransaction();
        //        dataContext.Transaction = transaction;

        //        //SellProduct sellProduct = model.SellProduct;

        //        if(sellProduct.SellProductId > 0)
        //        {
        //            var SoldItem = dataContext.SellProducts.Where(x => x.SellProductId == sellProduct.SellProductId).First();
        //            SoldItem.SellingStatus = 2;
        //            dataContext.SubmitChanges();
        //        }

        //        if(sellProduct.SellId > 0)
        //        {
        //            var SoldItem = dataContext.SellProducts.Where(x => x.SellProductId == sellProduct.SellProductId).First();
        //            var sold = dataContext.Sells.Where(x => x.SellId == sellProduct.SellId).First();
        //            sold.TotalAmount = sold.TotalAmount - SoldItem.BasicAmount;
        //            sold.DiscountAmount = sold.DiscountAmount - SoldItem.DiscountAmount;
        //            sold.NetAmount = sold.NetAmount - SoldItem.GrossAmount;
        //            sold.TaxableAmount = sold.TaxableAmount - SoldItem.TaxableAmount;
        //            sold.CGSTAmount = sold.CGSTAmount - SoldItem.CGSTAmount;
        //            sold.SGSTAmount = sold.SGSTAmount - SoldItem.SGSTAmount;
        //            sold.IGSTAmount = sold.IGSTAmount - SoldItem.IGSTAmount;
        //            sold.GrandTotal = Math.Round(sold.NetAmount);
        //            sold.RoundOff = (sold.GrandTotal - sold.NetAmount);
        //            dataContext.SubmitChanges();
        //        }

        //        if(sellProduct.ProductStockId > 0)
        //        {
        //            var product = dataContext.ProductStocks.Where(x => x.ProductStockId == sellProduct.ProductStockId).First();
        //            product.Quantity = product.Quantity + sellProduct.Quantity;
        //            dataContext.SubmitChanges();
        //        }

        //        transaction.Commit();
        //        response.Message = ConstantData.SuccessMessage;
        //    }
        //    catch (Exception ex)
        //    {
        //        transaction.Rollback();
        //        response.Message = ex.Message;
        //    }
        //    finally
        //    {
        //        if (null != dataContext.Connection)
        //            dataContext.Connection.Close();
        //    }
        //    return response;
        //}
    }
}
