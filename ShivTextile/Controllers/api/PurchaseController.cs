using Shiv;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/Purchase")]
    public class PurchaseController : ApiController
    {

        [HttpPost]
        [Route("ShopList")]
        public ExpandoObject ShopList(Shop model)
        {
            ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
            dynamic response = new ExpandoObject();
            try
            {
                var list = (from s in dataContext.Shops
                            select new
                            {
                                s.ShopId,
                                s.ShopName,
                                s.Address,
                                s.ContactNo,
                            }).ToList();
                response.ShopList = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("SupplierPaymentDetail")]
        public ExpandoObject SupplierPaymentDetail(Supplier model)
        {
            ShimlaDressDataContext dc = new ShimlaDressDataContext();
            dynamic response = new ExpandoObject();
            try
            {
                var list = (from p in dc.Purchases
                            join pi in dc.PurchaseProducts
                            on p.PurchaseId equals pi.PurchaseId
                            join p2 in dc.Products
                            on pi.ProductId equals p2.ProductId
                            where p.SupplierId == model.SupplierId
                            select new
                            {
                                p.SupplierId,
                                p.PurchaseId,
                                p.PartyType,
                                p.InvoiceDate,
                                p.InvoiceNo,
                                pi.DiscountAmount,
                                p.TotalProductAmount,
                                pi.MRP,
                                p.TotalCharges,
                                pi.SellingPrice,
                                pi.TaxableAmount,
                                pi.CGSTAmount,
                                pi.SGSTAmount,
                                pi.IGSTAmount,
                                p.NetAmount,
                                pi.CostPrice,
                                p.RoundOff,
                                pi.Quantity,
                                p.GrandTotal,
                                pi.BasicAmount,
                                pi.DiscountPercentage,
                                pi.GSTPercentage,
                                pi.GrossAmount,
                                p.PurchaseStatus,
                                p2.ProductName
                            }).ToList();
                response.SupplierPaymentDetail = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("PurchaseList")]
        public ExpandoObject PurchaseList(Purchase model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.Purchases
                           join s2 in dataContext.Shops on d1.ShopId equals s2.ShopId
                           join s1 in dataContext.Suppliers on d1.SupplierId equals s1.SupplierId
                           where (model.PurchaseId == d1.PurchaseId || model.PurchaseId == 0)
                           && (model.ShopId == d1.ShopId || model.ShopId == null)
                           orderby d1.PurchaseId descending
                           select new
                           {
                               d1.PurchaseId,
                               d1.PartyType,
                               PartyTypeName = Enum.GetName(typeof(PartyType), d1.PartyType),
                               d1.InvoiceDate,
                               d1.InvoiceNo,
                               d1.SupplierId,
                               s1.CompanyName,
                               s1.ContactPersonName,
                               d1.DiscountAmount,
                               d1.TotalProductAmount,
                               d1.TotalCharges,
                               d1.TaxableAmount,
                               d1.CGSTAmount,
                               d1.SGSTAmount,
                               d1.IGSTAmount,
                               d1.NetAmount,
                               d1.RoundOff,
                               d1.GrandTotal,
                               d1.PurchaseStatus,
                               d1.ShopId,
                               s2.ShopName
                           };

                ResponseMessage.PurchaseList = list.ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("PurchaseDetail")]
        public ExpandoObject PurchaseDetail(Purchase model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var purchase = (from d1 in dataContext.Purchases
                                join s2 in dataContext.Shops on d1.ShopId equals s2.ShopId
                                join s1 in dataContext.Suppliers on d1.SupplierId equals s1.SupplierId
                                where (model.PurchaseId == d1.PurchaseId)
                                select new
                                {
                                    d1.PurchaseId,
                                    d1.PartyType,
                                    PartyTypeName = Enum.GetName(typeof(PartyType), d1.PartyType),
                                    d1.InvoiceDate,
                                    d1.InvoiceNo,
                                    d1.SupplierId,
                                    s1.CompanyName,
                                    s1.ContactPersonName,
                                    d1.DiscountAmount,
                                    d1.TotalProductAmount,
                                    d1.TotalCharges,
                                    d1.TaxableAmount,
                                    d1.CGSTAmount,
                                    d1.SGSTAmount,
                                    d1.IGSTAmount,
                                    d1.NetAmount,
                                    d1.RoundOff,
                                    d1.GrandTotal,
                                    d1.PurchaseStatus,
                                    d1.ShopId,
                                    s2.ShopName
                                }).First();
                var PurchaseChargeList = (from p1 in dataContext.PurchaseCharges
                                          join h1 in dataContext.Heads on p1.HeadId equals h1.HeadId
                                          where p1.PurchaseId == model.PurchaseId
                                          select new
                                          {
                                              p1.PurchaseChargeId,
                                              p1.PurchaseId,
                                              p1.HeadId,
                                              h1.HeadName,
                                              p1.TaxableAmount,
                                              p1.GSTPercentage,
                                              p1.CGSTAmount,
                                              p1.SGSTAmount,
                                              p1.IGSTAmount,
                                              p1.GrossAmount,
                                              p1.UpdatedDate
                                          }).ToList();

                var PurchaseProductList = (from p1 in dataContext.PurchaseProducts
                                           join p2 in dataContext.Products on p1.ProductId equals p2.ProductId
                                           join p in dataContext.Purchases on p1.PurchaseId equals p.PurchaseId
                                           join u1 in dataContext.Units on p2.UnitId equals u1.UnitId
                                           join s1 in dataContext.ProductStocks on p1.ProductStockId equals s1.ProductStockId
                                           join s2 in dataContext.Sizes on s1.SizeId equals s2.SizeId
                                           join c1 in dataContext.Categories on p2.CategoryId equals c1.CategoryId
                                           where (model.PurchaseId == p1.PurchaseId)
                                           select new
                                           {
                                               p1.PurchaseProductId,
                                               p1.PurchaseId,
                                               p.InvoiceDate,
                                               p.InvoiceNo,
                                               p1.ProductStockId,
                                               s1.StockCode,
                                               p1.ProductId,
                                               p2.ProductName,
                                               p2.DesignNo,
                                               s2.SizeId,
                                               s2.SizeName,
                                               c1.CategoryName,
                                               p2.HSNCode,
                                               u1.UnitName,
                                               p1.MRP,
                                               p1.SellingPrice,
                                               p1.CostPrice,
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
                                               ProductDiscount = p2.DiscountPercentage
                                           }).ToList();

                ResponseMessage.Purchase = purchase;
                ResponseMessage.PurchaseChargeList = PurchaseChargeList;
                ResponseMessage.PurchaseProductList = PurchaseProductList;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }



        public class SavePurchaseModel
        {
            public Purchase Purchase { get; set; }
            public List<PurchaseCharge> PurchaseChargeList { get; set; }
            public List<PurchaseProduct> PurchaseProductList { get; set; }
            public int UpdatedBy { get; set; }

        }

        [HttpPost]
        [Route("savePurchase")]
        public ExpandoObject SavePurchase(SavePurchaseModel model)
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
                Purchase Purchase = null;
                var shopId = model.Purchase.ShopId;
                if (model.Purchase.PurchaseId > 0)
                {
                    Purchase = dataContext.Purchases.Where(x => x.PurchaseId == model.Purchase.PurchaseId).First();
                    //delete datas
                    var RemovePurchaseProducts = dataContext.PurchaseProducts.Where(x => x.PurchaseId == Purchase.PurchaseId && !model.PurchaseProductList.Select(y => y.PurchaseProductId).Contains(x.PurchaseProductId));
                    foreach (var p1 in RemovePurchaseProducts)
                    {
                        var productStock = dataContext.ProductStocks.First(x => x.ProductStockId == p1.ProductStockId);
                        productStock.Quantity -= p1.Quantity;
                        if (productStock.Quantity < 0)
                            throw new Exception("Negative stock !!, Negative stock found while deleting this purchase. Stock Code : " + productStock.StockCode);
                        dataContext.SubmitChanges();

                        dataContext.PurchaseProducts.DeleteOnSubmit(p1);
                        dataContext.SubmitChanges();

                        if (productStock.Quantity == 0 && !dataContext.PurchaseProducts.Any(x => x.ProductStockId == productStock.ProductStockId))
                        {
                            dataContext.ProductStocks.DeleteOnSubmit(productStock);
                            dataContext.SubmitChanges();
                        }
                    }

                    //dataContext.PurchaseProducts.DeleteAllOnSubmit(RemovePurchaseProducts);
                    //dataContext.SubmitChanges();

                    var RemovePurchaseCharges = dataContext.PurchaseCharges.Where(x => x.PurchaseId == Purchase.PurchaseId && !model.PurchaseChargeList.Select(y => y.PurchaseChargeId).Contains(x.PurchaseChargeId));
                    if (RemovePurchaseCharges.Any())
                    {
                        dataContext.PurchaseCharges.DeleteAllOnSubmit(RemovePurchaseCharges);
                        dataContext.SubmitChanges();
                    }
                }
                else
                    Purchase = new Purchase();
                Purchase.ShopId = model.Purchase.ShopId;
                Purchase.PartyType = model.Purchase.PartyType;
                Purchase.InvoiceDate = model.Purchase.InvoiceDate;
                Purchase.InvoiceNo = model.Purchase.InvoiceNo;
                Purchase.SupplierId = model.Purchase.SupplierId;
                Purchase.TotalProductAmount = model.Purchase.TotalProductAmount;
                Purchase.DiscountAmount = model.Purchase.DiscountAmount;
                Purchase.TotalCharges = model.Purchase.TotalCharges;
                Purchase.TaxableAmount = model.Purchase.TaxableAmount;
                Purchase.CGSTAmount = model.Purchase.CGSTAmount;
                Purchase.SGSTAmount = model.Purchase.SGSTAmount;
                Purchase.IGSTAmount = model.Purchase.IGSTAmount;
                Purchase.NetAmount = model.Purchase.NetAmount;
                Purchase.RoundOff = model.Purchase.RoundOff;
                Purchase.GrandTotal = model.Purchase.GrandTotal;
                Purchase.UpdatedBy = model.UpdatedBy;
                Purchase.UpdatedDate = DateTime.Now;
                Purchase.PurchaseStatus = model.Purchase.PurchaseStatus;

                if (Purchase.PurchaseId == 0)
                    dataContext.Purchases.InsertOnSubmit(Purchase);
                dataContext.SubmitChanges();

                model.PurchaseChargeList.ForEach(x1 =>
                {
                    PurchaseCharge purchaseCharge = null;
                    if (x1.PurchaseChargeId == 0)
                        purchaseCharge = new PurchaseCharge();
                    else
                        purchaseCharge = dataContext.PurchaseCharges.First(x => x.PurchaseChargeId == x1.PurchaseChargeId);
                    purchaseCharge.PurchaseId = Purchase.PurchaseId;
                    purchaseCharge.HeadId = x1.HeadId;
                    purchaseCharge.TaxableAmount = x1.TaxableAmount;
                    purchaseCharge.GSTPercentage = x1.GSTPercentage;
                    purchaseCharge.CGSTAmount = x1.CGSTAmount;
                    purchaseCharge.SGSTAmount = x1.SGSTAmount;
                    purchaseCharge.IGSTAmount = x1.IGSTAmount;
                    purchaseCharge.GrossAmount = x1.GrossAmount;
                    purchaseCharge.UpdatedBy = model.UpdatedBy;
                    purchaseCharge.UpdatedDate = DateTime.Now;
                    if (purchaseCharge.PurchaseChargeId == 0)
                        dataContext.PurchaseCharges.InsertOnSubmit(purchaseCharge);
                    dataContext.SubmitChanges();
                });

                model.PurchaseProductList.ForEach(x1 =>
                {
                    var product = dataContext.Products.First(x => x.ProductId == x1.ProductId);
                    decimal newStockQuantity = x1.Quantity;
                    PurchaseProduct PurchaseProduct = null;
                    if (x1.PurchaseProductId == 0)
                    {
                        PurchaseProduct = new PurchaseProduct();
                    }
                    else
                    {
                        PurchaseProduct = dataContext.PurchaseProducts.First(x => x.PurchaseProductId == x1.PurchaseProductId);
                        if (PurchaseProduct.Quantity != x1.Quantity)
                            newStockQuantity = x1.Quantity - PurchaseProduct.Quantity;
                        else
                            newStockQuantity = 0;
                    }
                    PurchaseProduct.PurchaseId = Purchase.PurchaseId;
                    PurchaseProduct.ProductId = x1.ProductId;
                    PurchaseProduct.SizeId = x1.SizeId;
                    PurchaseProduct.MRP = x1.MRP;
                    PurchaseProduct.SellingPrice = x1.SellingPrice;
                    PurchaseProduct.CostPrice = x1.CostPrice;
                    PurchaseProduct.DiscountPercentage = x1.DiscountPercentage;
                    PurchaseProduct.DiscountAmount = x1.DiscountAmount;
                    PurchaseProduct.BasicAmount = x1.BasicAmount;
                    PurchaseProduct.Quantity = x1.Quantity;
                    PurchaseProduct.TaxableAmount = x1.TaxableAmount;
                    PurchaseProduct.GSTPercentage = x1.GSTPercentage;
                    PurchaseProduct.CGSTAmount = x1.CGSTAmount;
                    PurchaseProduct.SGSTAmount = x1.SGSTAmount;
                    PurchaseProduct.IGSTAmount = x1.IGSTAmount;
                    PurchaseProduct.GrossAmount = x1.GrossAmount;
                    PurchaseProduct.UpdatedBy = model.UpdatedBy;
                    PurchaseProduct.UpdatedDate = DateTime.Now;

                    ProductStock productStock = null;
                    ProductStock editProductStock = null;
                    var productStocks = from p1 in dataContext.ProductStocks
                                        where p1.MRP == PurchaseProduct.MRP
                                        && p1.CostPrice == PurchaseProduct.CostPrice
                                        && p1.SellingPrice == PurchaseProduct.SellingPrice
                                        && p1.ProductId == PurchaseProduct.ProductId
                                        && p1.SizeId == PurchaseProduct.SizeId
                                        && p1.ShopId == Purchase.ShopId
                                        select p1;
                    if (productStocks.Any())
                    {
                        productStock = productStocks.First();
                        if (productStock.ProductStockId == PurchaseProduct.ProductStockId || PurchaseProduct.ProductStockId == 0)
                            productStock.Quantity += newStockQuantity;
                        else
                        {
                            productStock.Quantity += PurchaseProduct.Quantity;
                            editProductStock = dataContext.ProductStocks.First(x => x.ProductStockId == PurchaseProduct.ProductStockId);
                            if (editProductStock.Quantity < PurchaseProduct.Quantity)
                                throw new Exception(product.ProductName + " - " + product.HSNCode + " with stock code '" + editProductStock.StockCode + "' has no available stock. Quantity should not be more than " + editProductStock.Quantity);
                            editProductStock.Quantity -= PurchaseProduct.Quantity;
                            dataContext.SubmitChanges();
                        }
                    }
                    else
                    {
                        productStock = new ProductStock
                        {
                            ProductId = PurchaseProduct.ProductId,
                            SizeId = PurchaseProduct.SizeId,
                            MRP = PurchaseProduct.MRP,
                            CostPrice = PurchaseProduct.CostPrice,
                            SellingPrice = PurchaseProduct.SellingPrice,
                            Quantity = PurchaseProduct.Quantity,
                            ShopId = Purchase.ShopId,
                            StockCode = Purchase.ShopId == 1 ? AppData.GenerateStockCode(dataContext, (int)Purchase.ShopId) : Purchase.ShopId == 3 ? AppData.GenerateStockCode(dataContext, (int)Purchase.ShopId) : AppData.GenerateSVStockCode(dataContext, (int)Purchase.ShopId),
                        };
                        
                        if (PurchaseProduct.ProductStockId > 0)
                        {
                            editProductStock = dataContext.ProductStocks.First(x => x.ProductStockId == PurchaseProduct.ProductStockId);
                            if (editProductStock.Quantity < PurchaseProduct.Quantity)
                                throw new Exception(product.ProductName + " - " + product.HSNCode + " with stock code '" + editProductStock.StockCode + "' has no available stock. Quantity should not be more than " + editProductStock.Quantity);
                            editProductStock.Quantity -= PurchaseProduct.Quantity;
                            dataContext.SubmitChanges();
                        }
                    }
                    productStock.UpdatedBy = model.UpdatedBy;
                    productStock.UpdatedDate = DateTime.Now;
                    if (productStock.Quantity < 0)
                        throw new Exception("Negative stock !!, Kindely change the quantity of " + product.ProductName + " - " + product.HSNCode);
                    if (productStock.ProductStockId == 0)
                        dataContext.ProductStocks.InsertOnSubmit(productStock);
                    dataContext.SubmitChanges();

                    PurchaseProduct.ProductStockId = productStock.ProductStockId;
                    if (PurchaseProduct.PurchaseProductId == 0)
                        dataContext.PurchaseProducts.InsertOnSubmit(PurchaseProduct);
                    dataContext.SubmitChanges();

                    if (editProductStock != null)
                    {
                        if (editProductStock.Quantity == 0 && !dataContext.PurchaseProducts.Any(x => x.ProductStockId == editProductStock.ProductStockId))
                        {
                            dataContext.ProductStocks.DeleteOnSubmit(editProductStock);
                            dataContext.SubmitChanges();
                        }
                    }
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

        [HttpPost]
        [Route("deletePurchase")]
        public ExpandoObject DeletePurchase(Purchase model)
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
                var purchaseProducts = dataContext.PurchaseProducts.Where(x => x.PurchaseId == model.PurchaseId);
                foreach (var p1 in purchaseProducts)
                {
                    var productStock = dataContext.ProductStocks.First(x => x.ProductStockId == p1.ProductStockId);
                    productStock.Quantity -= p1.Quantity;
                    if (productStock.Quantity < 0)
                        throw new Exception("Negative stock !!, Negative stock found while deleting this purchase. Stock Code : " + productStock.StockCode);
                    dataContext.SubmitChanges();
                }

                dataContext.PurchaseProducts.DeleteAllOnSubmit(purchaseProducts);
                dataContext.SubmitChanges();

                var Purchase = dataContext.Purchases.Where(x => x.PurchaseId == model.PurchaseId).First();
                dataContext.Purchases.DeleteOnSubmit(Purchase);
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
    }
}
