using Shiv;
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/ProductStock")]
    public class ProductStockController : ApiController
    {

        [HttpGet]
        [Route("GetProductStockList")]
        public HttpResponseMessage GetProductStockList(int pageNumber = 1, int pageSize = 50000)
        {
            try
            {
                using (var context = new ShimlaDressDataContext())
                {
                    var productStockQuery = context.ProductStocks
                        .Select(ps => new
                        {
                            ps.ProductStockId,
                            ps.StockCode,
                            ps.ProductId,
                            ps.Product.ProductName
                        });

                    // Implement pagination
                    var paginatedData = productStockQuery
                        .Skip((pageNumber - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    var response = new
                    {
                        Data = paginatedData,
                        TotalRecords = productStockQuery.Count()
                    };

                    return Request.CreateResponse(HttpStatusCode.OK, response);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }



        public class StockHistoryModel
        {
            public string InvoiceType { get; set; }
            public string InvoiceNo { get; set; }
            public DateTime InvoiceDate { get; set; }
            public string StockCode { get; set; }
            public string ProductName { get; set; }
            public string SizeName { get; set; }
            public string CategoryName { get; set; }
            public string CompanyName { get; set; }
            public string HSNCode { get; set; }
            public string DesignNo { get; set; }
            public decimal Quantity { get; set; }
            public int ProductStockId { get; set; }
            public string UnitName { get; set; }
            public decimal MRP { get; set; }
            public decimal NetPrice { get; set; }
        }

        public class FilterProductStockModel
        {
            public int ProductId { get; set; }
            public int? ShopId { get; set; }
            public int? SupplierId { get; set; }
            public int? CategoryId { get; set; }
            public decimal? MinAmount { get; set; }
            public decimal? MaxAmount { get; set; }

            public int ProductStockId { get; set; }
            public string SearchProduct { get; set; }
        }

        [HttpPost]
        [Route("OnlyProductStockList")]
        public ExpandoObject OnlyProductStockList(FilterProductStockModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                dataContext.CommandTimeout = 60;
                DataLoadOptions loadOptions = new DataLoadOptions();
                loadOptions.LoadWith<ProductStock>(p1 => p1.Product);
                loadOptions.LoadWith<Product>(d1 => d1.Category);
                loadOptions.LoadWith<ProductStock>(p1 => p1.Shop);
                loadOptions.LoadWith<ProductStock>(p1 => p1.Size);
                loadOptions.LoadWith<Product>(d1 => d1.Unit);
                loadOptions.LoadWith<PurchaseProduct>(p => p.Purchase);
                loadOptions.LoadWith<Purchase>(p2 => p2.Supplier);
                dataContext.LoadOptions = loadOptions;
        
                var list = from p1 in dataContext.ProductStocks
                           join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                           join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                           join s1 in dataContext.PurchaseProducts on p1.ProductStockId equals s1.ProductStockId
                           join u1 in dataContext.Purchases on s1.PurchaseId equals u1.PurchaseId
                           //join s2 in dataContext.Shops on p1.ShopId equals s2.ShopId
                           where (model.ProductId == p1.ProductId || model.ProductId == 0)
                           && (model.ShopId == p1.ShopId || model.ShopId == null)
                           && (model.SupplierId == u1.SupplierId || model.SupplierId == null)
                           && (model.CategoryId == c1.CategoryId || model.CategoryId == null)
                           && (model.MinAmount <= p1.MRP || model.MinAmount == null)
                           && (model.MaxAmount >= p1.MRP || model.MaxAmount == null)
                           orderby p1.StockCode
                           select new
                           {
                               p1.Product.ProductName,
                               p1.ProductId,
                               p1.ProductStockId,
                               p1.StockCode,
                               p1.SellingPrice,
                               p1.CostPrice,
                               p1.MRP,
                               p1.Quantity,
                               //TotalPurchaseQuantity = (from pp in dataContext.PurchaseProducts 
                               //                       where pp.ProductStockId == p1.ProductStockId 
                               //                       select pp.Quantity).Sum(),
                               p1.Product.UnitId,
                               p1.Product.Unit.UnitName,
                               p1.SizeId,
                               p1.Size.SizeName,
                               p1.Product.CategoryId,
                               p1.Product.Category.CategoryName,
                               p1.Product.Category.ItemType,
                               p1.Product.DesignNo,
                               p1.Product.DiscountPercentage,
                               p1.Product.HSNCode,
                               p1.Product.CompanyName,
                               p1.ShopId,
                               p1.Shop.ShopName,
                           };
        
                ResponseMessage.OnlyProductStockList = list.Distinct().ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }


        public class FilterSupplierProductDetails
        {
            public int ProductId { get; set; }
            public int? ShopId { get; set; }
            public int? SupplierId { get; set; }
            public int? CategoryId { get; set; }
            public int ProductStockId { get; set; }
            public DateTime? FromDate { get; set; }
            public DateTime? toDate   { get; set; }
        }



        [HttpPost]
        [Route("SupplierProductDetails")]
        public ExpandoObject SupplierProductDetails(FilterSupplierProductDetails model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                dataContext.CommandTimeout = 60;
                DataLoadOptions loadOptions = new DataLoadOptions();
                loadOptions.LoadWith<ProductStock>(p1 => p1.Product);
                loadOptions.LoadWith<Product>(d1 => d1.Category);
                loadOptions.LoadWith<ProductStock>(p1 => p1.Shop);
                loadOptions.LoadWith<ProductStock>(p1 => p1.Size);
                loadOptions.LoadWith<Product>(d1 => d1.Unit);
                loadOptions.LoadWith<PurchaseProduct>(p => p.Purchase);
                loadOptions.LoadWith<Purchase>(p2 => p2.Supplier);
                dataContext.LoadOptions = loadOptions;

                var list = from p1 in dataContext.ProductStocks
                           join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                           join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                           join s1 in dataContext.PurchaseProducts on p1.ProductStockId equals s1.ProductStockId
                           join u1 in dataContext.Purchases on s1.PurchaseId equals u1.PurchaseId
                           join s2 in dataContext.Shops on p1.ShopId equals s2.ShopId
                           where (model.ProductId == p1.ProductId || model.ProductId == 0)
                           && (model.ShopId == p1.ShopId || model.ShopId == null)
                           && (model.SupplierId == u1.SupplierId || model.SupplierId == null)
                           && (model.CategoryId == c1.CategoryId || model.CategoryId == null)
                           && (model.FromDate <= u1.InvoiceDate.Date || model.FromDate == null)
                           && (model.toDate >= u1.InvoiceDate.Date || model.toDate == null)
                           
                           orderby p1.StockCode
                           select new
                           {

                               u1.InvoiceNo,
                               u1.InvoiceDate,
                               u1.SupplierId,
                               u1.Supplier.CompanyName,
                               p1.Product.ProductName,
                               p1.StockCode,
                               p1.CostPrice,
                               p1.MRP,
                               PurchaseQuintity = s1.Quantity,
                               AvalibleQuantity = p1.Quantity,
                            
                           };

                ResponseMessage.SupplierProductDetails = list.Distinct().ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }



        //write by akash //
        [HttpPost]
        [Route("OnlyProductStockListStockHistory")]
        public ExpandoObject OnlyProductStockListStockHistory(FilterProductStockModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                using (var dataContext = new ShimlaDressDataContext())
                {
                    dataContext.CommandTimeout = 60;

                    var productStockList = (from p1 in dataContext.ProductStocks
                                            join p in dataContext.Products on p1.ProductId equals p.ProductId
                                            join c in dataContext.Categories on p.CategoryId equals c.CategoryId
                                            join s in dataContext.Sizes on p1.SizeId equals s.SizeId
                                            join u in dataContext.Units on p.UnitId equals u.UnitId
                                            join sp in dataContext.Shops on p1.ShopId equals sp.ShopId into shopJoin
                                            from s1 in shopJoin.DefaultIfEmpty()
                                            join pp in dataContext.PurchaseProducts on p1.ProductStockId equals pp.ProductStockId
                                            join pur in dataContext.Purchases on pp.PurchaseId equals pur.PurchaseId
                                            where p1.Quantity > 0 &&
                                                  (model.ProductId == 0 || p1.ProductId == model.ProductId) &&
                                                  (model.ShopId == null || p1.ShopId == model.ShopId) &&
                                                  (model.SupplierId == null || pur.SupplierId == model.SupplierId) &&
                                                  (model.CategoryId == null || p.CategoryId == model.CategoryId) &&
                                                  (model.MinAmount == null || p1.MRP >= model.MinAmount) &&
                                                  (model.MaxAmount == null || p1.MRP <= model.MaxAmount) &&
                                                  (string.IsNullOrEmpty(model.SearchProduct) ||
                                                      p.ProductName.Contains(model.SearchProduct) ||
                                                      p1.StockCode.Contains(model.SearchProduct) ||
                                                      s.SizeName.Contains(model.SearchProduct))
                                            orderby p1.StockCode descending
                                            select new StockModel
                                            {
                                                ProductName = p.ProductName,
                                                ProductId = p1.ProductId,
                                                ProductStockId = p1.ProductStockId,
                                                StockCode = p1.StockCode,
                                                SellingPrice = p1.SellingPrice,
                                                CostPrice = p1.CostPrice,
                                                MRP = p1.MRP,
                                                Quantity = p1.Quantity,
                                                UnitId = p.UnitId,
                                                UnitName = u.UnitName,
                                                DiscountPercentage = p.DiscountPercentage,
                                                SizeId = s.SizeId,
                                                SizeName = s.SizeName,
                                                CategoryId = c.CategoryId,
                                                CategoryName = c.CategoryName,
                                                ShopId = p1.ShopId,
                                                ShopName = s1.ShopName,
                                                ItemType = c.ItemType,
                                                CompanyName = p.CompanyName,
                                                DesignNo = p.DesignNo,
                                                HSNCode = p.HSNCode,
                                                NetAmount = p1.SellingPrice - (p1.SellingPrice * (p.DiscountPercentage > 0 ? p.DiscountPercentage : 0m) / 100)
                                            }).Distinct().Take(50).ToList();

                    ResponseMessage.OnlyProductStockList = productStockList;
                    ResponseMessage.Message = ConstantData.SuccessMessage;
                }
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = $"Error: {ex.Message}";
                ResponseMessage.StackTrace = ex.StackTrace;
            }

            return ResponseMessage;
        }


        [HttpPost]
        [Route("ProductStockHistoryList")]
        public ExpandoObject ProductStockHistoryList(StockHistoryModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var purchase = (from p1 in dataContext.ProductStocks
                                join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                                join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                                join s1 in dataContext.Sizes on p1.SizeId equals s1.SizeId
                                join u1 in dataContext.Units on d1.UnitId equals u1.UnitId
                                join s2 in dataContext.Shops on p1.ShopId equals s2.ShopId
                                join pu1 in dataContext.PurchaseProducts on p1.ProductStockId equals pu1.ProductStockId
                                join pu2 in dataContext.Purchases on pu1.PurchaseId equals pu2.PurchaseId

                                where pu1.ProductStockId == model.ProductStockId

                                select new StockHistoryModel
                                {
                                    InvoiceType = "Purchase",
                                    InvoiceNo = pu2.InvoiceNo,
                                    InvoiceDate = pu2.InvoiceDate,
                                    ProductName = d1.ProductName,
                                    StockCode = p1.StockCode,
                                    Quantity = pu1.Quantity,
                                    SizeName = s1.SizeName,
                                    CategoryName = c1.CategoryName,
                                    DesignNo = d1.DesignNo,
                                    HSNCode = d1.HSNCode,
                                    CompanyName = d1.CompanyName,
                                    UnitName = u1.UnitName,
                                    MRP = p1.MRP,
                                    NetPrice = p1.SellingPrice
                                }).ToList();

                var sell = (from p1 in dataContext.ProductStocks
                            join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                            join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                            join s1 in dataContext.Sizes on p1.SizeId equals s1.SizeId
                            join u1 in dataContext.Units on d1.UnitId equals u1.UnitId
                            join s2 in dataContext.Shops on p1.ShopId equals s2.ShopId
                            join su1 in dataContext.SellProducts on p1.ProductStockId equals su1.ProductStockId
                            join su2 in dataContext.Sells on su1.SellId equals su2.SellId

                            where su1.ProductStockId == model.ProductStockId

                            select new StockHistoryModel
                            {
                                InvoiceType = "Sell",
                                InvoiceNo = su2.InvoiceNo,
                                InvoiceDate = su2.InvoiceDate,
                                ProductName = d1.ProductName,
                                StockCode = p1.StockCode,
                                Quantity = su1.Quantity,
                                SizeName = s1.SizeName,
                                CategoryName = c1.CategoryName,
                                DesignNo = d1.DesignNo,
                                HSNCode = d1.HSNCode,
                                CompanyName = d1.CompanyName,
                                UnitName = u1.UnitName,
                                MRP = su1.MRP,
                                NetPrice = su1.GrossAmount
                            }).ToList();

                purchase.AddRange(sell);

                var returnList = (from p1 in dataContext.ProductStocks
                                  join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                                  join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                                  join s1 in dataContext.Sizes on p1.SizeId equals s1.SizeId
                                  join u1 in dataContext.Units on d1.UnitId equals u1.UnitId
                                  join s2 in dataContext.Shops on p1.ShopId equals s2.ShopId
                                  join su1 in dataContext.SellProducts on p1.ProductStockId equals su1.ProductStockId
                                  join r1 in dataContext.ReturnProducts on su1.SellProductId equals r1.SellProductId
                                  join su2 in dataContext.Sells on r1.SellId equals su2.SellId

                                  where su1.ProductStockId == model.ProductStockId

                                  select new StockHistoryModel
                                  {
                                      InvoiceType = "Return",
                                      InvoiceNo = su2.InvoiceNo,
                                      InvoiceDate = su2.InvoiceDate,
                                      ProductName = d1.ProductName,
                                      StockCode = p1.StockCode,
                                      Quantity = r1.ReturnQuantity,
                                      SizeName = s1.SizeName,
                                      CategoryName = c1.CategoryName,
                                      DesignNo = d1.DesignNo,
                                      HSNCode = d1.HSNCode,
                                      CompanyName = d1.CompanyName,
                                      UnitName = u1.UnitName,
                                      MRP = su1.MRP,
                                      NetPrice = su1.GrossAmount
                                  }).ToList();

                purchase.AddRange(returnList);

                ResponseMessage.ProductStockHistoryList = purchase.OrderBy(x => x.InvoiceDate);
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        public class StockModel
        {
            public string ProductName { get; set; }
            public int ProductId { get; set; }
            public int ProductStockId { get; set; }
            public string StockCode { get; set; }
            public decimal SellingPrice { get; set; }
            public decimal CostPrice { get; set; }
            public decimal MRP { get; set; }
            public decimal Quantity { get; set; }
            public int? UnitId { get; set; }
            public string UnitName { get; set; }
            public int? ShopId { get; set; }
            public string ShopName { get; set; }
            public int? SizeId { get; set; }
            public string SizeName { get; set; }
            public int? CategoryId { get; set; }
            public string CategoryName { get; set; }
            public int? ItemType { get; set; }
            public string DesignNo { get; set; }
            public decimal DiscountPercentage { get; set; }
            public decimal? PurchaseDiscountPercentage { get; set; }
            public string HSNCode { get; set; }
            public string CompanyName { get; set; }
            public int? SupplierId { get; set; }
            public string SupplierName { get; set; }
            public decimal? GSTPercentage { get; set; }
            public decimal? IGSTAmount { get; set; }
            public decimal? SGSTAmount { get; set; }
            public decimal? CGSTAmount { get; set; }
            public decimal? TaxableAmount { get; set; }
            public decimal? PurchaseQuantity { get; set; }
            public decimal? NetAmount { get; set; }
        }

        public class ProductStockModel
        {
            public string StockCode { get; set; }
            public int PageNumber { get; set; }
            public int PageSize { get; set; }
        }

        //[HttpPost]
        //[Route("StockDetailForSell")]
        //public ExpandoObject StockDetailForSell(ProductStockModel model)
        //{
        //    dynamic ResponseMessage = new ExpandoObject();
        //    try
        //    {
        //        ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
        //        int pageSize = model.PageSize > 0 ? model.PageSize : 50; // Default page size
        //        int pageNumber = model.PageNumber > 0 ? model.PageNumber : 1;

        //        var productStocks = dataContext.ProductStocks
        //            .Where(x => x.StockCode.Contains(model.StockCode) && x.Quantity > 0)
        //            .OrderBy(x => x.StockCode)
        //            .Skip((pageNumber - 1) * pageSize)
        //            .Take(pageSize)
        //            .ToList();

        //        ResponseMessage.StockDetailForSell = productStocks;
        //        ResponseMessage.Message = ConstantData.SuccessMessage;
        //    }
        //    catch (Exception ex)
        //    {
        //        ResponseMessage.Message = ex.Message;
        //    }
        //    return ResponseMessage;
        //}

        //[HttpPost]
        //[Route("StockDetailForSell")]
        //public ExpandoObject StockDetailForSell(ProductStockModel model)
        //{
        //    dynamic ResponseMessage = new ExpandoObject();
        //    try
        //    {
        //        // Extract pagination parameters
        //        int pageNumber = model.PageNumber ?? 1; // Default to page 1
        //        int pageSize = model.PageSize ?? 50;   // Default to 50 records per page

        //        ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

        //        // Filter product stocks and apply pagination
        //        var productStocksQuery = dataContext.ProductStocks
        //            .Where(x => (string.IsNullOrEmpty(model.StockCode) || x.StockCode == model.StockCode) && x.Quantity > 0)
        //            .Skip((pageNumber - 1) * pageSize)
        //            .Take(pageSize);

        //        var productStocks = productStocksQuery.ToList();

        //        // Retrieve related data in batches
        //        var productIds = productStocks.Select(x => x.ProductId).ToList();
        //        var sizeIds = productStocks.Select(x => x.SizeId).ToList();
        //        var shopIds = productStocks.Select(x => x.ShopId).ToList();
        //        var products = dataContext.Products.Where(p => productIds.Contains(p.ProductId)).ToList();
        //        var sizes = dataContext.Sizes.Where(s => sizeIds.Contains(s.SizeId)).ToList();
        //        var shops = dataContext.Shops.Where(s => shopIds.Contains(s.ShopId)).ToList();

        //        // Map data to StockModel
        //        var productStockList = productStocks.Select(productStock =>
        //        {
        //            var product = products.FirstOrDefault(p => p.ProductId == productStock.ProductId);
        //            var size = sizes.FirstOrDefault(s => s.SizeId == productStock.SizeId);
        //            var shop = shops.FirstOrDefault(s => s.ShopId == productStock.ShopId);

        //            return new StockModel
        //            {
        //                ProductName = product?.ProductName,
        //                ProductId = productStock.ProductId,
        //                ProductStockId = productStock.ProductStockId,
        //                StockCode = productStock.StockCode,
        //                SellingPrice = productStock.SellingPrice,
        //                Quantity = productStock.Quantity,
        //                SizeId = size?.SizeId,
        //                SizeName = size?.SizeName,
        //                ShopId = shop?.ShopId,
        //                ShopName = shop?.ShopName,
        //                // Add other fields as needed
        //            };
        //        }).ToList();

        //        ResponseMessage.StockDetailForSell = productStockList;
        //        ResponseMessage.Message = ConstantData.SuccessMessage;
        //    }
        //    catch (Exception ex)
        //    {
        //        ResponseMessage.Message = ex.Message;
        //    }
        //    return ResponseMessage;
        //}


        [HttpPost]
        [Route("StockDetailForSell")]
        public ExpandoObject StockDetailForSell(ProductStock model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {

                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var productStocks = dataContext.ProductStocks.Where(x => x.StockCode == model.StockCode && x.Quantity > 0).ToList();
                var products = dataContext.Products.ToList();
                var categories = dataContext.Categories.ToList();
                var sizes = dataContext.Sizes.ToList();
                var units = dataContext.Units.ToList();
                var shops = dataContext.Shops.ToList();
                var purchaseProducts = dataContext.PurchaseProducts.ToList();
                var purchases = dataContext.Purchases.ToList();
                var suppliers = dataContext.Suppliers.ToList();

                var productStockList = new List<StockModel>();
                foreach (var productStock in productStocks)
                {
                    var stock = productStocks.FirstOrDefault(p => p.StockCode == productStock.StockCode);
                    var product = products.FirstOrDefault(p => p.ProductId == productStock.ProductId);
                    var category = product != null ? categories.FirstOrDefault(c => c.CategoryId == product.CategoryId) : null;
                    var size = sizes.FirstOrDefault(s => s.SizeId == productStock.SizeId);
                    var unit = product != null ? units.FirstOrDefault(u => u.UnitId == product.UnitId) : null;
                    var shop = shops.FirstOrDefault(s => s.ShopId == productStock.ShopId); // If needed
                    var purchaseProduct = purchaseProducts.FirstOrDefault(pp => pp.ProductStockId == productStock.ProductStockId);
                    var purchase = purchaseProduct != null ? purchases.FirstOrDefault(pp => pp.PurchaseId == purchaseProduct.PurchaseId) : null;
                    var supplier = purchase != null ? suppliers.FirstOrDefault(su => su.SupplierId == purchase.SupplierId) : null;

                    if (model.StockCode == productStock.StockCode || model.StockCode == null)
                    {
                        var netAmount = productStock.SellingPrice - ((product != null ? product.DiscountPercentage : 0) / 100);

                        productStockList.Add(new StockModel
                        {
                            ProductName = product != null ? product.ProductName : null,
                            ProductId = productStock.ProductId,
                            ProductStockId = productStock.ProductStockId,
                            StockCode = productStock.StockCode,
                            SellingPrice = productStock.SellingPrice,
                            CostPrice = productStock.CostPrice,
                            MRP = productStock.MRP,
                            Quantity = productStock.Quantity,
                            UnitId = product.UnitId,
                            UnitName = unit != null ? unit.UnitName : null,
                            SizeId = size?.SizeId,
                            SizeName = size != null ? size.SizeName : null,
                            CategoryId = product.CategoryId,
                            CategoryName = category != null ? category.CategoryName : null,
                            ItemType = category.ItemType,
                            DesignNo = product != null ? product.DesignNo : null,
                            DiscountPercentage = product.DiscountPercentage,
                            PurchaseDiscountPercentage = purchaseProduct?.DiscountPercentage,
                            HSNCode = product != null ? product.HSNCode : null,
                            CompanyName = product != null ? product.CompanyName : null,
                            ShopId = productStock.ShopId,
                            ShopName = shop != null ? shop.ShopName : null,
                            SupplierId = supplier?.SupplierId,
                            SupplierName = supplier != null ? supplier.CompanyName : null,
                            GSTPercentage = purchaseProduct?.GSTPercentage,
                            IGSTAmount = purchaseProduct?.IGSTAmount,
                            SGSTAmount = purchaseProduct?.SGSTAmount,
                            CGSTAmount = purchaseProduct?.CGSTAmount,
                            TaxableAmount = purchaseProduct?.TaxableAmount,
                            PurchaseQuantity = purchaseProduct?.Quantity,
                            NetAmount = netAmount
                        });
                    }
                }

                ResponseMessage.StockDetailForSell = productStockList.OrderByDescending(x => x.StockCode);

                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("ProductStockDetailForReturn")]
        public ExpandoObject ProductStockDetailForReturn(ProductStock model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                using (ShimlaDressDataContext dataContext = new ShimlaDressDataContext())
                {
                    // Optimized query for index utilization
                    var productStockList = (from p1 in dataContext.ProductStocks
                                            join p in dataContext.Products on p1.ProductId equals p.ProductId
                                            join pp in dataContext.PurchaseProducts on p1.ProductStockId equals pp.ProductStockId
                                            join pr in dataContext.Purchases on pp.PurchaseId equals pr.PurchaseId
                                            join c in dataContext.Categories on p.CategoryId equals c.CategoryId
                                            join s in dataContext.Sizes on p1.SizeId equals s.SizeId
                                            join u in dataContext.Units on p.UnitId equals u.UnitId
                                            join sp in dataContext.Shops on p1.ShopId equals sp.ShopId into shopJoin
                                            from s1 in shopJoin.DefaultIfEmpty()
                                            where (model.ProductId == 0 || p1.ProductId == model.ProductId)
                                            && (model.ProductStockId == 0 || p1.ProductStockId == model.ProductStockId)
                                                  && p1.Quantity > 0
                                            orderby p1.StockCode descending
                                            select new StockModel
                                            {
                                                ProductName = p.ProductName,
                                                ProductId = p1.ProductId,
                                                ProductStockId = p1.ProductStockId,
                                                SupplierId = pr.SupplierId,
                                                SupplierName = pr.Supplier.CompanyName,
                                                StockCode = p1.StockCode,
                                                SellingPrice = p1.SellingPrice,
                                                CostPrice = p1.CostPrice,
                                                MRP = p1.MRP,
                                                Quantity = p1.Quantity,
                                                UnitId = p.UnitId,
                                                UnitName = u.UnitName,
                                                DiscountPercentage = p.DiscountPercentage,
                                                PurchaseDiscountPercentage = pp.DiscountPercentage,
                                                GSTPercentage = pp.GSTPercentage,
                                                IGSTAmount = pp.IGSTAmount,
                                                SGSTAmount = pp.SGSTAmount,
                                                CGSTAmount = pp.CGSTAmount,
                                                SizeId = s.SizeId,
                                                SizeName = s.SizeName,
                                                CategoryId = c.CategoryId,
                                                CategoryName = c.CategoryName,
                                                ShopId = p1.ShopId,
                                                ShopName = s1.ShopName,
                                                NetAmount = p1.SellingPrice - (p1.SellingPrice * (p.DiscountPercentage > 0 ? p.DiscountPercentage : 0m) / 100)
                                            })
                                            .ToList(); // Fetch all results in a single call

                    ResponseMessage.ProductStockDetailForReturn = productStockList;
                    ResponseMessage.Message = ConstantData.SuccessMessage;
                }

            }
            catch (Exception ex)
            {
                ResponseMessage.Message = $"Error: {ex.Message}";
                ResponseMessage.StackTrace = ex.StackTrace;
            }

            return ResponseMessage;
        }


        public class ProductStockInputModel
        {
            public int ProductId { get; set; }
            public int ProductStockId { get; set; }
            public string SearchProduct { get; set; }
        }

        [HttpPost]
        [Route("ProductStockDetailList")]


        public ExpandoObject ProductStockDetailList(ProductStockInputModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                using (ShimlaDressDataContext dataContext = new ShimlaDressDataContext())
                {
                    // Optimized query for index utilization
                    var productStockList = (from p1 in dataContext.ProductStocks
                                            join p in dataContext.Products on p1.ProductId equals p.ProductId
                                            join c in dataContext.Categories on p.CategoryId equals c.CategoryId
                                            join s in dataContext.Sizes on p1.SizeId equals s.SizeId
                                            join u in dataContext.Units on p.UnitId equals u.UnitId
                                            join sp in dataContext.Shops on p1.ShopId equals sp.ShopId into shopJoin
                                            from s1 in shopJoin.DefaultIfEmpty()
                                            where p1.Quantity > 0 &&
                                                        (
                                                            model.ProductId > 0
                                                            ? p1.ProductId == model.ProductId
                                                             : (string.IsNullOrEmpty(model.SearchProduct) ||
                                                             p.ProductName.Contains(model.SearchProduct) ||
                                                             p1.StockCode.Contains(model.SearchProduct) ||
                                                             s.SizeName.Contains(model.SearchProduct))
      )
                                            orderby p1.StockCode descending
                                            select new StockModel
                                            {
                                                ProductName = p.ProductName,
                                                ProductId = p1.ProductId,
                                                ProductStockId = p1.ProductStockId,
                                                StockCode = p1.StockCode,
                                                SellingPrice = p1.SellingPrice,
                                                CostPrice = p1.CostPrice,
                                                MRP = p1.MRP,
                                                Quantity = p1.Quantity,
                                                UnitId = p.UnitId,
                                                UnitName = u.UnitName,
                                                DiscountPercentage = p.DiscountPercentage,
                                                SizeId = s.SizeId,
                                                SizeName = s.SizeName,
                                                CategoryId = c.CategoryId,
                                                CategoryName = c.CategoryName,
                                                ShopId = p1.ShopId,
                                                ShopName = s1.ShopName,
                                                ItemType = c.ItemType,
                                                NetAmount = p1.SellingPrice - (p1.SellingPrice * (p.DiscountPercentage > 0 ? p.DiscountPercentage : 0m) / 100)
                                            }).Take(30)
                                            .ToList();

                    ResponseMessage.ProductStockList = productStockList;
                    ResponseMessage.Message = ConstantData.SuccessMessage;
                }

            }
            catch (Exception ex)
            {
                ResponseMessage.Message = $"Error: {ex.Message}";
                ResponseMessage.StackTrace = ex.StackTrace;
            }

            return ResponseMessage;
        }

        [HttpPost]
        [Route("FilterProductStockDetailList")]
        public ExpandoObject FilterProductStockDetailList(ProductStock model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                using (ShimlaDressDataContext dataContext = new ShimlaDressDataContext())
                {
                    // Optimized query for index utilization
                    var productStockList = (from p1 in dataContext.ProductStocks
                                            join p in dataContext.Products on p1.ProductId equals p.ProductId
                                            join c in dataContext.Categories on p.CategoryId equals c.CategoryId
                                            join s in dataContext.Sizes on p1.SizeId equals s.SizeId
                                            join u in dataContext.Units on p.UnitId equals u.UnitId
                                            join sp in dataContext.Shops on p1.ShopId equals sp.ShopId into shopJoin
                                            from s1 in shopJoin.DefaultIfEmpty() // Handle nullable ShopId
                                            where (model.ProductId == 0 || p1.ProductId == model.ProductId) // Filter by indexed ProductId
                                            && (model.ProductStockId == 0 || p1.ProductStockId == model.ProductStockId) // Filter by indexed ProductId
                                                  && p1.Quantity > 0 // Indexed column
                                            orderby p1.StockCode descending // Optimize sorting by clustered index
                                            select new StockModel
                                            {
                                                ProductName = p.ProductName,
                                                ProductId = p1.ProductId,
                                                ProductStockId = p1.ProductStockId,
                                                StockCode = p1.StockCode,
                                                SellingPrice = p1.SellingPrice,
                                                CostPrice = p1.CostPrice,
                                                MRP = p1.MRP,
                                                Quantity = p1.Quantity,
                                                UnitId = p.UnitId,
                                                UnitName = u.UnitName,
                                                DiscountPercentage = p.DiscountPercentage,
                                                SizeId = s.SizeId,
                                                SizeName = s.SizeName,
                                                CategoryId = c.CategoryId,
                                                CategoryName = c.CategoryName,
                                                ShopId = p1.ShopId,
                                                ShopName = s1.ShopName,
                                                NetAmount = p1.SellingPrice - (p1.SellingPrice * (p.DiscountPercentage > 0 ? p.DiscountPercentage : 0m) / 100)
                                            })
                                            .ToList(); // Fetch all results in a single call

                    ResponseMessage.FilterProductStockDetailList = productStockList;
                    ResponseMessage.Message = ConstantData.SuccessMessage;
                }

            }
            catch (Exception ex)
            {
                ResponseMessage.Message = $"Error: {ex.Message}";
                ResponseMessage.StackTrace = ex.StackTrace;
            }

            return ResponseMessage;
        }


        //[HttpPost]
        //[Route("ProductStockDetailList")]
        //public ExpandoObject ProductStockDetailList(ProductStock model)
        //{
        //    dynamic ResponseMessage = new ExpandoObject();
        //    try
        //    {
        //        ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

        //        var productStocks = dataContext.ProductStocks.Where(x => x.Quantity > 0).ToList();
        //        var products = dataContext.Products.ToList();
        //        var categories = dataContext.Categories.ToList();
        //        var sizes = dataContext.Sizes.ToList();
        //        var units = dataContext.Units.ToList();
        //        var shops = dataContext.Shops.ToList();
        //        var purchaseProducts = dataContext.PurchaseProducts.ToList();
        //        var purchases = dataContext.Purchases.ToList();
        //        var suppliers = dataContext.Suppliers.ToList();

        //        var productStockList = new List<StockModel>();
        //        foreach (var productStock in productStocks)
        //        {
        //            var product = products.FirstOrDefault(p => p.ProductId == productStock.ProductId);
        //            var category = product != null ? categories.FirstOrDefault(c => c.CategoryId == product.CategoryId) : null;
        //            var size = sizes.FirstOrDefault(s => s.SizeId == productStock.SizeId);
        //            var unit = product != null ? units.FirstOrDefault(u => u.UnitId == product.UnitId) : null;
        //            var shop = shops.FirstOrDefault(s => s.ShopId == productStock.ShopId); // If needed
        //            var purchaseProduct = purchaseProducts.FirstOrDefault(pp => pp.ProductStockId == productStock.ProductStockId);
        //            var purchase = purchaseProduct != null ? purchases.FirstOrDefault(pp => pp.PurchaseId == purchaseProduct.PurchaseId) : null;
        //            var supplier = purchase != null ? suppliers.FirstOrDefault(su => su.SupplierId == purchase.SupplierId) : null;

        //            if (model.ProductId == productStock.ProductId || model.ProductId == 0)
        //            {
        //                var netAmount = productStock.SellingPrice - ((product != null ? product.DiscountPercentage : 0) / 100);

        //                productStockList.Add(new StockModel
        //                {
        //                    ProductName = product != null ? product.ProductName : null,
        //                    ProductId = productStock.ProductId,
        //                    ProductStockId = productStock.ProductStockId,
        //                    StockCode = productStock.StockCode,
        //                    SellingPrice = productStock.SellingPrice,
        //                    CostPrice = productStock.CostPrice,
        //                    MRP = productStock.MRP,
        //                    Quantity = productStock.Quantity,
        //                    UnitId = product.UnitId,
        //                    UnitName = unit != null ? unit.UnitName : null,
        //                    SizeId = size?.SizeId,
        //                    SizeName = size != null ? size.SizeName : null,
        //                    CategoryId = product.CategoryId,
        //                    CategoryName = category != null ? category.CategoryName : null,
        //                    ItemType = category.ItemType,
        //                    DesignNo = product != null ? product.DesignNo : null,
        //                    DiscountPercentage = product.DiscountPercentage,
        //                    PurchaseDiscountPercentage = purchaseProduct?.DiscountPercentage,
        //                    HSNCode = product != null ? product.HSNCode : null,
        //                    CompanyName = product != null ? product.CompanyName : null,
        //                    ShopId = productStock.ShopId,
        //                    ShopName = shop != null ? shop.ShopName : null,
        //                    SupplierId = supplier?.SupplierId,
        //                    SupplierName = supplier != null ? supplier.CompanyName : null,
        //                    GSTPercentage = purchaseProduct?.GSTPercentage,
        //                    IGSTAmount = purchaseProduct?.IGSTAmount,
        //                    SGSTAmount = purchaseProduct?.SGSTAmount,
        //                    CGSTAmount = purchaseProduct?.CGSTAmount,
        //                    TaxableAmount = purchaseProduct?.TaxableAmount,
        //                    PurchaseQuantity = purchaseProduct?.Quantity,
        //                    NetAmount = netAmount
        //                });
        //            }
        //        }

        //        ResponseMessage.ProductStockList = productStockList.OrderByDescending(x => x.StockCode);

        //        ResponseMessage.Message = ConstantData.SuccessMessage;
        //    }
        //    catch (Exception ex)
        //    {
        //        ResponseMessage.Message = ex.Message;
        //    }
        //    return ResponseMessage;
        //}

        [HttpPost]
        [Route("ProductStockDetail")]
        public ExpandoObject ProductStockDetail(ProductStock model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                model.StockCode = model.StockCode.ToLower();
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = (from p1 in dataContext.ProductStocks
                            join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                            join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                            join s1 in dataContext.Sizes on p1.SizeId equals s1.SizeId
                            join u1 in dataContext.Units on d1.UnitId equals u1.UnitId
                            where p1.StockCode.ToLower().Contains(model.StockCode)
                            //|| d1.HSNCode.ToLower().StartsWith(model.StockCode)
                            //|| d1.ProductName.ToLower().StartsWith(model.StockCode)
                            //|| s1.SizeName.ToLower().StartsWith(model.StockCode)
                            orderby p1.StockCode
                            select new
                            {
                                d1.ProductName,
                                p1.ProductId,
                                p1.ProductStockId,
                                p1.StockCode,
                                p1.SellingPrice,
                                p1.MRP,
                                p1.Quantity,
                                u1.UnitName,
                                s1.SizeName,
                                c1.CategoryName,
                                c1.ItemType,
                                d1.DesignNo,
                                d1.DiscountPercentage,
                                d1.HSNCode,
                                p1.ShopId,
                                NetAmount = Math.Round((p1.SellingPrice - ((p1.SellingPrice * d1.DiscountPercentage) / 100)), MidpointRounding.AwayFromZero)
                            }).ToList();

                ResponseMessage.ProductStockList = list;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("ProductStockList")]
        public ExpandoObject ProductStockList(ProductStock model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from p1 in dataContext.ProductStocks
                           join s2 in dataContext.Shops on p1.ShopId equals s2.ShopId
                           //join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                           //join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                           join s1 in dataContext.Sizes on p1.SizeId equals s1.SizeId
                           //join u1 in dataContext.Units on d1.UnitId equals u1.UnitId
                           where (model.ProductId == p1.ProductId || model.ProductId == 0)
                           orderby p1.StockCode
                           select new
                           {
                               //d1.ProductName,
                               p1.ProductId,
                               p1.ProductStockId,
                               p1.StockCode,
                               p1.SizeId,
                               s1.SizeName,
                               p1.SellingPrice,
                               p1.CostPrice,
                               p1.MRP,
                               p1.Quantity,
                               p1.ShopId,
                               //s2.ShopName
                               //d1.UnitId,
                               //u1.UnitName,
                               //d1.SizeId,
                               //s1.SizeName,
                               //d1.CategoryId,
                               //c1.CategoryName,
                               //d1.DesignNo,
                               //d1.DiscountPercentage,
                               //d1.HSNCode,
                               //d1.CompanyName,
                           };

                ResponseMessage.ProductStockList = list.ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }
        [HttpPost]
        [Route("GetProductStockByExactCode")]
        public ExpandoObject GetProductStockByExactCode(ProductStockInputModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                using (ShimlaDressDataContext dataContext = new ShimlaDressDataContext())
                {
                    var stock = (from p1 in dataContext.ProductStocks
                                 join p in dataContext.Products on p1.ProductId equals p.ProductId
                                 join c in dataContext.Categories on p.CategoryId equals c.CategoryId
                                 join s in dataContext.Sizes on p1.SizeId equals s.SizeId
                                 join u in dataContext.Units on p.UnitId equals u.UnitId
                                 join sp in dataContext.Shops on p1.ShopId equals sp.ShopId into shopJoin
                                 from s1 in shopJoin.DefaultIfEmpty()
                                 where p1.StockCode == model.SearchProduct
                                 select new StockModel
                                 {
                                     ProductName = p.ProductName,
                                     ProductId = p1.ProductId,
                                     ProductStockId = p1.ProductStockId,
                                     StockCode = p1.StockCode,
                                     SellingPrice = p1.SellingPrice,
                                     CostPrice = p1.CostPrice,
                                     MRP = p1.MRP,
                                     Quantity = p1.Quantity,
                                     UnitId = p.UnitId,
                                     UnitName = u.UnitName,
                                     DiscountPercentage = p.DiscountPercentage,
                                     SizeId = s.SizeId,
                                     SizeName = s.SizeName,
                                     CategoryId = c.CategoryId,
                                     CategoryName = c.CategoryName,
                                     ShopId = p1.ShopId,
                                     ShopName = s1.ShopName,
                                     ItemType = c.ItemType,
                                     NetAmount = p1.SellingPrice - (p1.SellingPrice * (p.DiscountPercentage > 0 ? p.DiscountPercentage : 0m) / 100)
                                 }).FirstOrDefault();

                    if (stock == null)
                    {
                        ResponseMessage.Message = "No stock found for this code.";
                    }
                    else
                    {
                        ResponseMessage.ProductStock = stock;
                        ResponseMessage.Message = ConstantData.SuccessMessage;
                    }
                }
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = $"Error: {ex.Message}";
            }
            return ResponseMessage;
        }

        public class UpdateStockMrpDiscountModel
        {
            public int ProductStockId { get; set; }
            public int ProductId { get; set; }
            public decimal MRP { get; set; }
            public decimal DiscountPercentage { get; set; }
            public int UpdatedBy { get; set; }
        }

        [HttpPost]
        [Route("UpdateProductStockMrpDiscount")]
        public ExpandoObject UpdateProductStockMrpDiscount(UpdateStockMrpDiscountModel model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                if (model == null || model.ProductStockId <= 0)
                {
                    ResponseMessage.Message = "Invalid product stock details.";
                    return ResponseMessage;
                }

                if (model.MRP < 0)
                {
                    ResponseMessage.Message = "MRP cannot be negative.";
                    return ResponseMessage;
                }

                if (model.DiscountPercentage < 0 || model.DiscountPercentage > 100)
                {
                    ResponseMessage.Message = "Discount percentage must be between 0 and 100.";
                    return ResponseMessage;
                }

                using (ShimlaDressDataContext dataContext = new ShimlaDressDataContext())
                {
                    var productStock = dataContext.ProductStocks.FirstOrDefault(x => x.ProductStockId == model.ProductStockId);
                    if (productStock == null)
                    {
                        ResponseMessage.Message = "Product stock record not found.";
                        return ResponseMessage;
                    }

                    var product = dataContext.Products.FirstOrDefault(x => x.ProductId == productStock.ProductId);
                    if (product == null)
                    {
                        ResponseMessage.Message = "Product record not found.";
                        return ResponseMessage;
                    }

                    DateTime now = DateTime.Now;

                    // Keep SellingPrice aligned with MRP so barcode printing and billing reflect the edited MRP.
                    productStock.MRP = model.MRP;
                    productStock.SellingPrice = model.MRP;
                    productStock.UpdatedDate = now;
                    if (model.UpdatedBy > 0)
                        productStock.UpdatedBy = model.UpdatedBy;

                    product.DiscountPercentage = model.DiscountPercentage;
                    product.UpdatedDate = now;
                    if (model.UpdatedBy > 0)
                        product.UpdatedBy = model.UpdatedBy;

                    dataContext.SubmitChanges();

                    ResponseMessage.ProductStockId = productStock.ProductStockId;
                    ResponseMessage.ProductId = product.ProductId;
                    ResponseMessage.MRP = productStock.MRP;
                    ResponseMessage.SellingPrice = productStock.SellingPrice;
                    ResponseMessage.DiscountPercentage = product.DiscountPercentage;
                    ResponseMessage.Message = ConstantData.SuccessMessage;
                }
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        //[HttpPost]
        //[Route("saveProductStock")]
        //public ExpandoObject SaveProductStock(ProductStock model)
        //{
        //    dynamic ResponseMessage = new ExpandoObject();
        //    try
        //    {
        //        ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
        //        ProductStock ProductStock = null;
        //        if (model.ProductStockId > 0)
        //            ProductStock = dataContext.ProductStocks.Where(x => x.ProductStockId == model.ProductStockId).First();
        //        else
        //            ProductStock = new ProductStock();
        //        ProductStock.UpdatedDate = DateTime.Now;
        //        ProductStock.ProductStockName = model.ProductStockName;
        //        ProductStock.UnitId = model.UnitId;
        //        ProductStock.SizeId = model.SizeId;
        //        ProductStock.CategoryId = model.CategoryId;
        //        ProductStock.DesignNo = model.DesignNo;
        //        ProductStock.DiscountPercentage = model.DiscountPercentage;
        //        ProductStock.HSNCode = model.HSNCode;
        //        ProductStock.CompanyName = model.CompanyName;
        //        ProductStock.Status = model.Status;
        //        ProductStock.UpdatedBy = model.UpdatedBy;

        //        if (ProductStock.ProductStockId == 0)
        //            dataContext.ProductStocks.InsertOnSubmit(ProductStock);
        //        dataContext.SubmitChanges();
        //        ResponseMessage.ProductStockId = ProductStock.ProductStockId;
        //        ResponseMessage.Message = ConstantData.SuccessMessage;
        //    }
        //    catch (Exception ex)
        //    {
        //        if (ex.Message.Contains("IX"))
        //            ResponseMessage.Message = "This record is already exist";
        //        else
        //            ResponseMessage.Message = ex.Message;
        //    }
        //    return ResponseMessage;
        //}

    }
}
