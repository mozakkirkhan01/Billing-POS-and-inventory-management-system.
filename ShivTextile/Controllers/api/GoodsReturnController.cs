using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Dynamic;
using System.Data.Common;
using Shiv;
using ShivTextile.Models;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/goodReturn")]
    public class GoodsReturnController : ApiController
    {
        [HttpPost]
        [Route("GRDataReport")]
        public ExpandoObject GRDataReport(GoodsReturnModel model)
        {
            dynamic response = new ExpandoObject();
            ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
            try
            {
                var list = (from gs in dataContext.GrSuppliers
                            join s in dataContext.Suppliers on gs.SupplierId equals s.SupplierId
                            where (model.FromDate == null || model.FromDate <= gs.GrDate.Date)
                            && (model.ToDate == null || model.ToDate >= gs.GrDate.Date)
                            && (model.ShopId == 0 || model.ShopId == dataContext.Employees.Where(x => x.EmployeeId == gs.GrBy).First().ShopId)
                            select new
                            {
                                gs.GrSupplierId,
                                gs.SupplierId,
                                gs.GrCode,
                                gs.GrDate,
                                s.CompanyName,
                                s.FullAddress,
                                s.MobileNo,
                                s.GSTNo,
                                gs.TotalQuantity,
                                gs.TotalTaxableAmount,
                                gs.TotalGSTAmount,
                                gs.TotalAmount
                            }).ToList();

                response.GRDataReport = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("GRDataDetailReport")]
        public ExpandoObject GRDataDetailReport(GrSupplier model)
        {
            dynamic response = new ExpandoObject();
            ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
            try
            {
                var list = (from g in dataContext.GrProductDetails
                            join gs in dataContext.GrSuppliers on g.GrSupplierId equals gs.GrSupplierId
                            where g.GrSupplierId == model.GrSupplierId
                            select new
                            {
                                g.GrProductDetailId,
                                g.CategoryName,
                                g.ProductName,
                                g.Rate,
                                g.CostPrice,
                                g.Quantity,
                                g.DiscountPercentage,
                                g.TaxableAmount,
                                g.GstPercentage,
                                g.SGSTAmount,
                                g.CGSTAmount,
                                g.IGSTAmount,
                                g.GrossAmount,
                                g.GoodsReturnId,
                            }).ToList();
                response.GRDataDetailReport = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("SaveGRBill")]
        public ExpandoObject SaveGRBill(GoodsReturnModel model)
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

                GrSupplier gr = null;
                if (model.Supplier.GrSupplierId > 0)
                {
                    gr = dataContext.GrSuppliers.Where(x => x.GrSupplierId == model.Supplier.GrSupplierId).First();

                }
                else
                    gr = new GrSupplier();
                gr.SupplierId = model.Supplier.SupplierId;
                gr.GrCode = AppData.GenerateGRCode(dataContext);
                gr.GrDate = DateTime.Now;
                gr.GrBy = model.EmployeeId;
                gr.TotalQuantity = model.Supplier.TotalQuantity;
                gr.TotalTaxableAmount = model.Supplier.TotalTaxableAmount;
                gr.TotalGSTAmount = model.Supplier.TotalGSTAmount;
                gr.TotalAmount = model.Supplier.TotalAmount;

                if (gr.GrSupplierId == 0)
                    dataContext.GrSuppliers.InsertOnSubmit(gr);
                dataContext.SubmitChanges();

                model.ProductDetail.ToList().ForEach(pd1 =>
                {
                    GrProductDetail goodsReturnProduct = null;
                    if (pd1.GrProductDetailId != 0)
                        goodsReturnProduct = dataContext.GrProductDetails.Where(x => x.GrProductDetailId == pd1.GrProductDetailId).First();
                    else
                        goodsReturnProduct = new GrProductDetail();
                    goodsReturnProduct.GrSupplierId = gr.GrSupplierId;
                    goodsReturnProduct.CategoryName = pd1.CategoryName;
                    goodsReturnProduct.ProductName = pd1.ProductName;
                    goodsReturnProduct.Rate = pd1.Rate;
                    goodsReturnProduct.CostPrice = pd1.CostPrice;
                    goodsReturnProduct.Quantity = pd1.Quantity;
                    goodsReturnProduct.DiscountPercentage = pd1.DiscountPercentage;
                    goodsReturnProduct.TaxableAmount = pd1.TaxableAmount;
                    goodsReturnProduct.GstPercentage = pd1.GstPercentage;
                    goodsReturnProduct.SGSTAmount = pd1.SGSTAmount;
                    goodsReturnProduct.CGSTAmount = pd1.CGSTAmount;
                    goodsReturnProduct.IGSTAmount = pd1.IGSTAmount;
                    goodsReturnProduct.GrossAmount = pd1.GrossAmount;
                    goodsReturnProduct.GoodsReturnId = pd1.GoodsReturnId;
                    if (goodsReturnProduct.GrProductDetailId == 0)
                        dataContext.GrProductDetails.InsertOnSubmit(goodsReturnProduct);
                    dataContext.SubmitChanges();

                });

                transaction.Commit();
                IsCompleted = true;
                response.GrSupplierId = gr.GrSupplierId;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                if (!IsCompleted)
                    transaction.Rollback();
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
        public class GoodsReturnModel
        {
            public GrSupplier Supplier { get; set; }
            public List<GrProductDetail> ProductDetail { get; set; }
            public List<GoodsReturn> goods { get; set; }
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public int EmployeeId { get; set; }
            public int? SupplierId { get; set; }
            public int GrSupplierId { get; set; }
            public int ShopId { get; set; }
            public DateTime? GRDate { get; set; }
        }

        [HttpPost]
        [Route("PrintGoodsReturnList")]
        public ExpandoObject PrintGoodsReturnList(GoodsReturnModel model)
        {
            dynamic response = new ExpandoObject();
            ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
            try
            {
                var list = (from g in dataContext.GoodsReturns
                            join p in dataContext.Products on g.ProductId equals p.ProductId
                            join c in dataContext.Categories on p.CategoryId equals c.CategoryId
                            where (model.FromDate == null || model.FromDate <= g.GRDate.Date)
                            && (model.ToDate == null || model.ToDate >= g.GRDate.Date)
                            && (model.SupplierId == g.SupplierId)
                            select new
                            {
                                g.GoodsReturnId,
                                g.GoodsReturnCode,
                                g.InvoiceNo,
                                g.ProductId,
                                g.ProductName,
                                c.CategoryName,
                                g.MRP,
                                g.Rate,
                                g.DiscountPercentage,
                                g.CostPrice,
                                g.Quantity,
                                g.UnitName,
                                g.GSTPercentage,
                                g.TaxableAmount,
                                g.CGSTAmount,
                                g.SGSTAmount,
                                g.IGSTAmount,
                                GstAmount = g.CGSTAmount + g.SGSTAmount + g.IGSTAmount,
                                g.GrossAmount,
                                g.GRDate,
                                g.GRBy,
                                g.SupplierId,
                                g.SupplierName,
                                GrByName = dataContext.Employees.Where(x => x.EmployeeId == g.GRBy).First().EmployeeName
                            }).ToList();

                var list1 = (from g in dataContext.GrProductDetails
                             join gs in dataContext.GrSuppliers on g.GrSupplierId equals gs.GrSupplierId
                             where gs.SupplierId == model.SupplierId
                             select new
                             {
                                 g.GrProductDetailId,
                                 g.CategoryName,
                                 g.ProductName,
                                 g.Rate,
                                 g.CostPrice,
                                 g.Quantity,
                                 g.DiscountPercentage,
                                 g.TaxableAmount,
                                 g.GstPercentage,
                                 g.SGSTAmount,
                                 g.CGSTAmount,
                                 g.IGSTAmount,
                                 g.GrossAmount,
                                 g.GoodsReturnId,
                             }).ToList();

                var filteredList = list.Where(item => !list1.Any(l1 => l1.GoodsReturnId == item.GoodsReturnId)).ToList();
                response.PrintGoodsReturnList = filteredList;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("GoodsReturnList")]
        public ExpandoObject GoodsReturnList(GoodsReturnModel model)
        {
            dynamic response = new ExpandoObject();
            ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
            try
            {
                var list = (from g in dataContext.GoodsReturns
                            join p in dataContext.Products on g.ProductId equals p.ProductId
                            join c in dataContext.Categories on p.CategoryId equals c.CategoryId
                            where (model.FromDate == null || model.FromDate <= g.GRDate.Date)
                            && (model.ToDate == null || model.ToDate >= g.GRDate.Date)
                            select new
                            {
                                g.GoodsReturnId,
                                g.InvoiceNo,
                                g.ProductId,
                                g.ProductName,
                                c.CategoryName,
                                g.MRP,
                                g.Rate,
                                g.DiscountPercentage,
                                g.CostPrice,
                                g.Quantity,
                                g.UnitName,
                                g.GSTPercentage,
                                g.TaxableAmount,
                                g.CGSTAmount,
                                g.SGSTAmount,
                                g.IGSTAmount,
                                g.GrossAmount,
                                g.GRDate,
                                g.GRBy,
                                g.SupplierId,
                                g.SupplierName,
                                GrByName = dataContext.Employees.Where(x => x.EmployeeId == g.GRBy).First().EmployeeName
                            }).ToList();
                response.GoodsReturnList = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("SaveGoodsReturn")]
        public ExpandoObject SaveGoodsReturn(GoodsReturnModel model)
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

                model.goods.ToList().ForEach(pd1 =>
                {
                    GoodsReturn goodsReturn = null;
                    if (pd1.GoodsReturnId != 0)
                        goodsReturn = dataContext.GoodsReturns.Where(x => x.GoodsReturnId == pd1.GoodsReturnId).First();
                    else
                        goodsReturn = new GoodsReturn();
                    goodsReturn.GoodsReturnCode = AppData.GenerateGRCode(dataContext);
                    goodsReturn.InvoiceNo = pd1.InvoiceNo;
                    goodsReturn.ProductId = pd1.ProductId;
                    goodsReturn.ProductName = pd1.ProductName;
                    goodsReturn.SupplierId = pd1.SupplierId;
                    goodsReturn.SupplierName = pd1.SupplierName;
                    goodsReturn.MRP = pd1.MRP;
                    goodsReturn.Rate = pd1.Rate;
                    goodsReturn.DiscountPercentage = pd1.DiscountPercentage;
                    goodsReturn.CostPrice = pd1.CostPrice;
                    goodsReturn.Quantity = pd1.Quantity;
                    goodsReturn.UnitName = pd1.UnitName;
                    goodsReturn.GSTPercentage = pd1.GSTPercentage;
                    goodsReturn.TaxableAmount = pd1.TaxableAmount;
                    goodsReturn.CGSTAmount = pd1.CGSTAmount;
                    goodsReturn.SGSTAmount = pd1.SGSTAmount;
                    goodsReturn.IGSTAmount = pd1.IGSTAmount;
                    goodsReturn.GrossAmount = pd1.GrossAmount;
                    goodsReturn.ProductStockId = pd1.ProductStockId;
                    goodsReturn.GRDate = model.GRDate ?? DateTime.Now;
                    goodsReturn.GRBy = model.EmployeeId;
                    if (goodsReturn.GoodsReturnId == 0)
                        dataContext.GoodsReturns.InsertOnSubmit(goodsReturn);
                    dataContext.SubmitChanges();

                    var productStock = dataContext.ProductStocks.Where(x => x.ProductStockId == pd1.ProductStockId).First();
                    if (productStock.ProductStockId > 0)
                        productStock.Quantity -= pd1.Quantity;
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
