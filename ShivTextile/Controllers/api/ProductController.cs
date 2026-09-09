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
    [RoutePrefix("api/Product")]
    public class ProductController : ApiController
    {
        public class ProductModel
        {
            private int _ProductId;

            private string _ProductName;

            private int _UnitId;

            private int _CategoryId;

            private string _DesignNo;

            private decimal _DiscountPercentage;

            private string _HSNCode;

            private string _CompanyName;

            private byte _Status;

            private System.DateTime _UpdatedDate;

            private int _UpdatedBy;

            public int ProductId { get => _ProductId; set => _ProductId = value; }
            public string ProductName { get => _ProductName; set => _ProductName = value; }
            public int UnitId { get => _UnitId; set => _UnitId = value; }
            public int CategoryId { get => _CategoryId; set => _CategoryId = value; }
            public string DesignNo { get => _DesignNo; set => _DesignNo = value; }
            public decimal DiscountPercentage { get => _DiscountPercentage; set => _DiscountPercentage = value; }
            public string HSNCode { get => _HSNCode; set => _HSNCode = value; }
            public string CompanyName { get => _CompanyName; set => _CompanyName = value; }
            public byte Status { get => _Status; set => _Status = value; }
            public DateTime UpdatedDate { get => _UpdatedDate; set => _UpdatedDate = value; }
            public int UpdatedBy { get => _UpdatedBy; set => _UpdatedBy = value; }
            public string StatusName { get; set; }
            public string UnitName { get; set; }
            public string CategoryName { get; set; }
            public decimal Quantity { get; set; }
            public int? ItemType { get; set; }
        }

        public class Products
        {
            public string SearchKeyword { get; set; }
            public int PageSize { get; set; } = 30;

            public int ProductId { get; set; }

            public byte Status { get; set; }

        }
        //code write by vikash sir //
        [HttpPost]
        [Route("ProductListAll")]
        public ExpandoObject ProductList(Product model)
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

                var products = dataContext.Products.Where(x => x.ProductId == model.ProductId || model.ProductId == 0 && (model.Status == x.Status || model.Status == 0)).ToList();
                var productIds = products.Select(s => s.ProductId).ToList();

                var allproductStocks = new List<ProductStock>();
                // Retrieve ProductStocks in batches
                foreach (var batch in SplitList(productIds))
                {
                    var batchproductStocks = dataContext.ProductStocks
                        .Where(sp => batch.Contains(sp.ProductId))
                        .ToList();
                    allproductStocks.AddRange(batchproductStocks);
                }

                var categories = dataContext.Categories.ToList();
                var units = dataContext.Units.ToList();
                var mergeProductModel = new List<ProductModel>();
                foreach (var data in products)
                {
                    var productStock = allproductStocks.Where(pp => pp.ProductId == data.ProductId).ToList();
                    var SumStockQuantity = productStock.Sum(x => x.Quantity);
                    if (productStock == null) continue; // Skip if no matching ProductStock found

                    var category = categories.First(c => c.CategoryId == data.CategoryId);
                    var unit = units.FirstOrDefault(u => u.UnitId == data.UnitId);

                    mergeProductModel.Add(new ProductModel
                    {
                        ProductId = data.ProductId,
                        ProductName = data.ProductName,
                        UnitId = data.UnitId,
                        UnitName = unit.UnitName,
                        ItemType = category.ItemType,
                        //d1.SizeId,
                        //s1.SizeName,
                        CategoryId = data.CategoryId,
                        CategoryName = category.CategoryName,
                        DesignNo = data.DesignNo,
                        DiscountPercentage = data.DiscountPercentage,
                        HSNCode = data.HSNCode,
                        CompanyName = data.CompanyName,
                        Quantity = SumStockQuantity,
                        // SearchProduct = d1.ProductName + " - " + d1.HSNCode +
                        Status = data.Status,
                        StatusName = Enum.GetName(typeof(Status), data.Status),
                        UpdatedDate = data.UpdatedDate,
                    });
                }

                //var list = from d1 in dataContext.Products
                //           join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                //           //join s1 in dataContext.Sizes on d1.SizeId equals s1.SizeId
                //           join u1 in dataContext.Units on d1.UnitId equals u1.UnitId
                //           join ps1 in dataContext.ProductStocks on d1.ProductId equals ps1.ProductId into subStocks
                //           where (model.ProductId == d1.ProductId || model.ProductId == 0)
                //           && (model.Status == d1.Status || model.Status == 0)
                //           orderby d1.ProductName
                //           select new
                //           {
                //               d1.ProductId,
                //               d1.ProductName,
                //               d1.UnitId,
                //               u1.UnitName,
                //               c1.ItemType,
                //               //d1.SizeId,
                //               //s1.SizeName,
                //               d1.CategoryId,
                //               c1.CategoryName,
                //               d1.DesignNo,
                //               d1.DiscountPercentage,
                //               d1.HSNCode,
                //               d1.CompanyName,
                //               Quantity = subStocks.Any() ? subStocks.Sum(x => x.Quantity) : 0,
                //               // SearchProduct = d1.ProductName + " - " + d1.HSNCode +
                //               d1.Status,
                //               StatusName = Enum.GetName(typeof(Status), d1.Status),
                //               d1.UpdatedDate,
                //           };

                //ResponseMessage.ProductList = list.ToList();
                ResponseMessage.ProductList = mergeProductModel;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        // code write by akash //


        //[HttpPost]
        //[Route("ProductListPaginated")]
        //public ExpandoObject ProductListPaginated(ProductPaginationModel model)
        //{
        //    dynamic ResponseMessage = new ExpandoObject();
        //    try
        //    {
        //        using (var dataContext = new ShimlaDressDataContext())
        //        {
        //            var query = dataContext.Products.AsQueryable();

        //            // Apply filters
        //            if (model.ProductId > 0)
        //                query = query.Where(p => p.ProductId == model.ProductId);

        //            if (model.Status > 0)
        //                query = query.Where(p => p.Status == model.Status);

        //            var totalCount = query.Count();

        //            // Apply pagination
        //            var products = query
        //                .OrderBy(p => p.ProductName)
        //                .Skip((model.PageNumber - 1) * model.PageSize)
        //                .Take(model.PageSize)
        //                .ToList();

        //            var productIds = products.Select(p => p.ProductId).ToList();

        //            var productStocks = dataContext.ProductStocks
        //                .Where(ps => productIds.Contains(ps.ProductId))
        //                .ToList();

        //            var categories = dataContext.Categories.ToList();
        //            var units = dataContext.Units.ToList();

        //            var mergeProductModel = products.Select(data =>
        //            {
        //                var stockList = productStocks.Where(s => s.ProductId == data.ProductId).ToList();
        //                var sumStock = stockList.Sum(s => s.Quantity);
        //                var category = categories.FirstOrDefault(c => c.CategoryId == data.CategoryId);
        //                var unit = units.FirstOrDefault(u => u.UnitId == data.UnitId);

        //                return new ProductModel
        //                {
        //                    ProductId = data.ProductId,
        //                    ProductName = data.ProductName,
        //                    UnitId = data.UnitId,
        //                    UnitName = unit?.UnitName ?? "",
        //                    //ItemType = category?.ItemType ?? "",
        //                    CategoryId = data.CategoryId,
        //                    CategoryName = category?.CategoryName ?? "",
        //                    DesignNo = data.DesignNo,
        //                    DiscountPercentage = data.DiscountPercentage,
        //                    HSNCode = data.HSNCode,
        //                    CompanyName = data.CompanyName,
        //                    Quantity = sumStock,
        //                    Status = data.Status,
        //                    StatusName = Enum.GetName(typeof(Status), data.Status),
        //                    UpdatedDate = data.UpdatedDate,
        //                };
        //            }).ToList();

        //            ResponseMessage.TotalCount = totalCount;
        //            ResponseMessage.ProductList = mergeProductModel;
        //            ResponseMessage.Message = ConstantData.SuccessMessage;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ResponseMessage.Message = ex.Message;
        //    }
        //    return ResponseMessage;
        //}
        //public class ProductPaginationModel
        //{
        //    public int ProductId { get; set; }
        //    public int Status { get; set; }
        //    public int PageNumber { get; set; } = 1;
        //    public int PageSize { get; set; } = 100; // Fetch 100 per page
        //}



        //[HttpPost]
        //[Route("ProductListAll")]
        //public ExpandoObject ProductList(Product model)
        //{
        //    dynamic ResponseMessage = new ExpandoObject();
        //    try
        //    {
        //        using (var dataContext = new ShimlaDressDataContext())
        //        {
        //            // Add this using statement at the top of your file if not already present:
        //            // using System.Data.Entity;

        //            // Single optimized query with joins and aggregation
        //            var query = from p in dataContext.Products
        //                        join c in dataContext.Categories on p.CategoryId equals c.CategoryId
        //                        join u in dataContext.Units on p.UnitId equals u.UnitId into unitJoin
        //                        from u in unitJoin.DefaultIfEmpty()
        //                        join ps in dataContext.ProductStocks on p.ProductId equals ps.ProductId into stockJoin
        //                        where (model.ProductId == 0 || p.ProductId == model.ProductId)
        //                           && (model.Status == 0 || p.Status == model.Status)
        //                        group new { p, c, u, ps = stockJoin } by new
        //                        {
        //                            p.ProductId,
        //                            p.ProductName,
        //                            p.UnitId,
        //                            UnitName = u.UnitName,
        //                            c.ItemType,
        //                            p.CategoryId,
        //                            c.CategoryName,
        //                            p.DesignNo,
        //                            p.DiscountPercentage,
        //                            p.HSNCode,
        //                            p.CompanyName,
        //                            p.Status,
        //                            p.UpdatedDate
        //                        } into grouped
        //                        select new ProductModel
        //                        {
        //                            ProductId = grouped.Key.ProductId,
        //                            ProductName = grouped.Key.ProductName,
        //                            UnitId = grouped.Key.UnitId,
        //                            UnitName = grouped.Key.UnitName,
        //                            ItemType = grouped.Key.ItemType,
        //                            CategoryId = grouped.Key.CategoryId,
        //                            CategoryName = grouped.Key.CategoryName,
        //                            DesignNo = grouped.Key.DesignNo,
        //                            DiscountPercentage = grouped.Key.DiscountPercentage,
        //                            HSNCode = grouped.Key.HSNCode,
        //                            CompanyName = grouped.Key.CompanyName,
        //                            Quantity = grouped.SelectMany(g => g.ps).Sum(ps => ps.Quantity),
        //                            Status = grouped.Key.Status,
        //                            StatusName = Enum.GetName(typeof(Status), grouped.Key.Status),
        //                            UpdatedDate = grouped.Key.UpdatedDate
        //                        };

        //            // Execute query and order results
        //            var productList = query;


        //            ResponseMessage.ProductList = productList;
        //            ResponseMessage.Message = ConstantData.SuccessMessage;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ResponseMessage.Message = ex.Message;
        //    }
        //    return ResponseMessage;
        //}

        // Alternative approach with pagination for very large datasets
        //[HttpPost]
        //[Route("ProductListPaginated")]
        //public ExpandoObject ProductListPaginated(ProductPaginationModel model)
        //{
        //    dynamic ResponseMessage = new ExpandoObject();
        //    try
        //    {
        //        using (var dataContext = new ShimlaDressDataContext())
        //        {
        //            var baseQuery = from p in dataContext.Products
        //                            join c in dataContext.Categories on p.CategoryId equals c.CategoryId
        //                            join u in dataContext.Units on p.UnitId equals u.UnitId into unitJoin
        //                            from u in unitJoin.DefaultIfEmpty()
        //                            where (model.ProductId == 0 || p.ProductId == model.ProductId)
        //                               && (model.Status == 0 || p.Status == model.Status)
        //                               && (string.IsNullOrEmpty(model.SearchText) ||
        //                                   p.ProductName.Contains(model.SearchText) ||
        //                                   c.CategoryName.Contains(model.SearchText) ||
        //                                   p.CompanyName.Contains(model.SearchText))
        //                            select new
        //                            {
        //                                p,
        //                                c,
        //                                u.UnitName
        //                            };

        //            // Sorting
        //            switch (model.SortField)
        //            {
        //                case "ProductName":
        //                    baseQuery = model.SortDirection == "desc"
        //                        ? baseQuery.OrderByDescending(x => x.p.ProductName)
        //                        : baseQuery.OrderBy(x => x.p.ProductName);
        //                    break;
        //                case "CategoryName":
        //                    baseQuery = model.SortDirection == "desc"
        //                        ? baseQuery.OrderByDescending(x => x.c.CategoryName)
        //                        : baseQuery.OrderBy(x => x.c.CategoryName);
        //                    break;
        //                case "CompanyName":
        //                    baseQuery = model.SortDirection == "desc"
        //                        ? baseQuery.OrderByDescending(x => x.p.CompanyName)
        //                        : baseQuery.OrderBy(x => x.p.CompanyName);
        //                    break;
        //                default:
        //                    baseQuery = baseQuery.OrderBy(x => x.p.ProductName);
        //                    break;
        //            }

        //            var totalCount = baseQuery.Count();

        //            var result = baseQuery
        //                .Skip(model.PageSize * (model.PageNumber - 1))
        //                .Take(model.PageSize)
        //                .ToList();

        //            var productList = result.Select(x => new ProductModel
        //            {
        //                ProductId = x.p.ProductId,
        //                ProductName = x.p.ProductName,
        //                CategoryId = x.p.CategoryId,
        //                CategoryName = x.c.CategoryName,
        //                CompanyName = x.p.CompanyName,
        //                UnitId = x.p.UnitId,
        //                UnitName = x.UnitName,
        //                DesignNo = x.p.DesignNo,
        //                DiscountPercentage = x.p.DiscountPercentage,
        //                HSNCode = x.p.HSNCode,
        //                Status = x.p.Status,
        //                StatusName = Enum.GetName(typeof(Status), x.p.Status),
        //                UpdatedDate = x.p.UpdatedDate,
        //                Quantity = dataContext.ProductStocks
        //                           .Where(s => s.ProductId == x.p.ProductId)
        //                           .Sum(s => (int?)s.Quantity) ?? 0
        //            }).ToList();

        //            ResponseMessage.ProductList = productList;
        //            ResponseMessage.TotalCount = totalCount;
        //            ResponseMessage.PageNumber = model.PageNumber;
        //            ResponseMessage.PageSize = model.PageSize;
        //            ResponseMessage.TotalPages = (int)Math.Ceiling((double)totalCount / model.PageSize);
        //            ResponseMessage.Message = ConstantData.SuccessMessage;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ResponseMessage.Message = ex.Message;
        //    }
        //    return ResponseMessage;
        //}


        //// Model for pagination
        //public class ProductPaginationModel
        //{
        //    public int PageNumber { get; set; } = 1;
        //    public int PageSize { get; set; } = 20;
        //    public int ProductId { get; set; } = 0;
        //    public int Status { get; set; } = 0;
        //    public string SearchText { get; set; } = string.Empty;
        //    public string SortField { get; set; } = "ProductName";
        //    public string SortDirection { get; set; } = "asc";
        //}


        [HttpPost]
        [Route("ProductList")]
        public ExpandoObject ProductList(Products model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();

                // 1. Filter + search + limit result
                var query = dataContext.Products
                    .Where(x =>
                        (model.ProductId == 0 || x.ProductId == model.ProductId) &&
                        (model.Status == 0 || x.Status == model.Status) &&
                        (string.IsNullOrEmpty(model.SearchKeyword) ||
                         x.ProductName.Contains(model.SearchKeyword) ||
                         x.HSNCode.Contains(model.SearchKeyword)))
                    .OrderByDescending(x => x.ProductName)
                    .Take(model.PageSize);

                var products = query.ToList();
                var productIds = products.Select(p => p.ProductId).ToList();

                // 2. Fetch ProductStocks in one go (no need to batch)
                var allproductStocks = dataContext.ProductStocks
                    .Where(sp => productIds.Contains(sp.ProductId))
                    .ToList();

                // 3. Load supporting data (categories, units)
                var categories = dataContext.Categories.ToList();
                var units = dataContext.Units.ToList();

                // 4. Merge into final model
                var mergeProductModel = new List<ProductModel>();
                foreach (var data in products)
                {
                    var productStock = allproductStocks.Where(pp => pp.ProductId == data.ProductId).ToList();
                    var sumStockQuantity = productStock.Sum(x => x.Quantity);

                    var category = categories.FirstOrDefault(c => c.CategoryId == data.CategoryId);
                    var unit = units.FirstOrDefault(u => u.UnitId == data.UnitId);

                    if (category == null || unit == null) continue;

                    mergeProductModel.Add(new ProductModel
                    {
                        ProductId = data.ProductId,
                        ProductName = data.ProductName,
                        UnitId = data.UnitId,
                        UnitName = unit.UnitName,
                        ItemType = category.ItemType,
                        CategoryId = data.CategoryId,
                        CategoryName = category.CategoryName,
                        DesignNo = data.DesignNo,
                        DiscountPercentage = data.DiscountPercentage,
                        HSNCode = data.HSNCode,
                        CompanyName = data.CompanyName,
                        Quantity = sumStockQuantity,
                        Status = data.Status,
                        StatusName = Enum.GetName(typeof(Status), data.Status),
                        UpdatedDate = data.UpdatedDate,
                    });
                }

                // 5. Return the response
                ResponseMessage.ProductList = mergeProductModel;
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        

        [HttpPost]
        [Route("saveProduct")]
        public ExpandoObject SaveProduct(Product model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                Product Product = null;
                if (model.ProductId > 0)
                    Product = dataContext.Products.Where(x => x.ProductId == model.ProductId).First();
                else
                    Product = new Product();
                Product.UpdatedDate = DateTime.Now;
                Product.ProductName = model.ProductName;
                Product.UnitId = model.UnitId;
                //Product.SizeId = model.SizeId;
                Product.CategoryId = model.CategoryId;
                Product.DesignNo = model.DesignNo;
                Product.DiscountPercentage = model.DiscountPercentage;
                Product.HSNCode = model.HSNCode;
                Product.CompanyName = model.CompanyName;
                Product.Status = model.Status;
                Product.UpdatedBy = model.UpdatedBy;

                if (Product.ProductId == 0)
                    dataContext.Products.InsertOnSubmit(Product);
                dataContext.SubmitChanges();
                ResponseMessage.ProductId = Product.ProductId;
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
        [Route("deleteProduct")]
        public ExpandoObject DeleteProduct(Product model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var Product = dataContext.Products.Where(x => x.ProductId == model.ProductId).First();
                dataContext.Products.DeleteOnSubmit(Product);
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
