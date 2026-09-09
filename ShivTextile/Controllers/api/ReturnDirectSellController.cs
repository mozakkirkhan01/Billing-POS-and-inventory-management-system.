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
    [RoutePrefix("api/returnDirSell")]
    public class ReturnDirectSellController : ApiController
    {
        public class SellDateModel
        {
            public DirectSell Sell { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public int DirectSellId { get; set; }
            public int EmployeeId { get; set; }
            public int ShopId { get; set; }
        }

        [HttpPost]
        [Route("DirectSellReturnList")]
        public ExpandoObject DirectSellReturnList(SellDateModel model)
        {
            dynamic response = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                
                var list = (from s in dataContext.DirectSells
                            join s1 in dataContext.ReturnDirectSells on s.DirectSellId equals s1.NewDirectSellId
                            join s2 in dataContext.DirectSells on s1.DirectSellId equals s2.DirectSellId
                            join i1 in dataContext.DirectSellProducts on s1.DirectSellProductId equals i1.DirectSellProductId
                            where i1.SellingStatus == 2
                            && s1.ReturnDate.Date >= model.FromDate.Date
                            && s1.ReturnDate.Date <= model.ToDate.Date
                            && (model.EmployeeId == 0 || model.EmployeeId == s1.ReturnBy)
                            && (model.ShopId == 0 || model.ShopId == dataContext.Employees.First(e => e.EmployeeId == s1.ReturnBy).ShopId)
                            select new
                            {
                                s.DirectSellId,
                                ReturnSellId = s2.DirectSellId,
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
                                s1.ProductName,
                                s1.SellingPrice,
                                Quantity = s1.ReturnQuantity,
                                s1.DiscountPercentage,
                                s1.TaxableAmount,
                                s1.GSTPercentage,
                                s1.GrossAmount,
                                //s.MRP,
                                s1.ReturnBy,
                                ReturnByName = dataContext.Employees.Where(x => x.EmployeeId == s1.ReturnBy).FirstOrDefault().EmployeeName,
                                s1.ReturnDate
                            }).ToList();
                response.DirectSellReturnList = list;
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
            public List<ReturnDirectSell> returns { get; set; }
            public decimal Quantity { get; set; }

        }

        [HttpPost]
        [Route("SaveNewDirectSellItem")]
        public ExpandoObject SaveNewDirectSellItem(SaveSellModel model)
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
                Sell.InvoiceDate = DateTime.Now;
                Sell.CustomerName = dataContext.DirectSells.Where(x => x.DirectSellId == model.returns.First().DirectSellId).First().CustomerName;
                Sell.MobileNo = dataContext.DirectSells.Where(x => x.DirectSellId == model.returns.First().DirectSellId).First().MobileNo;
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
                    if(x1.EmployeeId == null)
                    {
                        throw new Exception("Employee User cannot be null");
                    }
                    SellProduct.EmployeeId = x1.EmployeeId;
                    SellProduct.SellingStatus = 1;
                    //SellProduct.ProductStockId = x1.ProductStockId;
                    if (SellProduct.DirectSellProductId == 0)
                        dataContext.DirectSellProducts.InsertOnSubmit(SellProduct);
                    dataContext.SubmitChanges();

                });

                foreach (var list in model.returns)
                {
                    ReturnDirectSell product = null;
                    if (list.ReturnDirectSellId > 0)
                    {
                        product = dataContext.ReturnDirectSells.Where(x => x.ReturnDirectSellId == list.ReturnDirectSellId).First();

                    }

                    if (list.ReturnDirectSellId == 0)
                    {
                        product = new ReturnDirectSell();
                        product.DirectSellId = list.DirectSellId;
                        product.DirectSellProductId = list.DirectSellProductId;
                        product.ProductName = list.ProductName;
                        product.ReturnQuantity = model.returns.First().ReturnQuantity;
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
                        product.NewDirectSellId = Sell.DirectSellId;
                        dataContext.ReturnDirectSells.InsertOnSubmit(product);
                        dataContext.SubmitChanges();

                        if (list.DirectSellProductId > 0)
                        {
                            var SoldItem = dataContext.DirectSellProducts.Where(x => x.DirectSellProductId == list.DirectSellProductId).First();
                            SoldItem.SellingStatus = 2;
                            dataContext.SubmitChanges();
                        }

                    }
                }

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

        public class ReturnProductModel
        {
            public List<ReturnDirectSell> returns { get; set; }
            public int EmployeeId { get; set; }
            public decimal Quantity { get; set; }
        }

        [HttpPost]
        [Route("SaveReturnDirectSell")]
        public ExpandoObject SaveReturnDirectSell(SaveSellModel model)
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
                Sell.InvoiceDate = DateTime.Now;
                Sell.CustomerName = dataContext.DirectSells.Where(x => x.DirectSellId == model.returns.First().DirectSellId).First().CustomerName;
                Sell.MobileNo = dataContext.DirectSells.Where(x => x.DirectSellId == model.returns.First().DirectSellId).First().MobileNo;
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

                if (Sell.DirectSellId == 0)
                    dataContext.DirectSells.InsertOnSubmit(Sell);
                dataContext.SubmitChanges();

                foreach (var list in model.returns)
                {
                    ReturnDirectSell product = null;
                    if (list.ReturnDirectSellId > 0)
                    {
                        product = dataContext.ReturnDirectSells.Where(x => x.ReturnDirectSellId == list.ReturnDirectSellId).First();

                    }

                    if (list.ReturnDirectSellId == 0)
                    {
                        product = new ReturnDirectSell();
                        product.DirectSellId = list.DirectSellId;
                        product.DirectSellProductId = list.DirectSellProductId;
                        product.ProductName = list.ProductName;
                        product.ReturnQuantity = model.returns.First().ReturnQuantity;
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
                        product.NewDirectSellId = Sell.DirectSellId;
                        dataContext.ReturnDirectSells.InsertOnSubmit(product);
                        dataContext.SubmitChanges();

                        if (list.DirectSellProductId > 0)
                        {
                            var SoldItem = dataContext.DirectSellProducts.Where(x => x.DirectSellProductId == list.DirectSellProductId).First();
                            SoldItem.SellingStatus = 2;
                            dataContext.SubmitChanges();
                        }

                    }
                }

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
