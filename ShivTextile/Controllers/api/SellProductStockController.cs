using Shiv;
using System;
using System.Linq;
using System.Web.Http;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/sellProductStock")]
    public class SellProductStockController : ApiController
    {
        private ShimlaDressDataContext _context;

        // Constructor to initialize the LINQ to SQL DataContext
        public SellProductStockController()
        {
            _context = new ShimlaDressDataContext(); // Replace with your actual context if necessary
        }

        // Endpoint to get the list of product stocks based on search term
        [HttpGet]
        [Route("GetProductStockList")]
        public IHttpActionResult GetProductStockList(string searchTerm)
        {
            try
            {
                var products = _context.ProductStocks
                    .Where(p => p.StockCode.Contains(searchTerm) || p.Product.ProductName.Contains(searchTerm))
                    .Select(p => new
                    {
                        p.ProductStockId,
                        p.StockCode,
                        p.ProductId,
                        p.Product.ProductName
                    })
                    .ToList(); // Fetch the data

                return Ok(products);
            }
            catch (Exception ex)
            {
                // Handle any errors here (e.g., log the error)
                return InternalServerError(ex);
            }
        }

        // Endpoint to get detailed information of a product by ProductStockId
        [HttpGet]
        [Route("GetProductDetails/{id}")]
        public IHttpActionResult GetProductDetails(int id)
        {
            try
            {
                var productDetails = _context.ProductStocks
                    .Where(p => p.ProductStockId == id)
                    .Select(p => new
                    {
                        p.Product.ProductName,
                        p.ProductId,
                        p.ProductStockId,
                        p.StockCode,
                        p.SellingPrice,
                        p.CostPrice,
                        p.MRP,
                        p.Quantity,
                        p.Product.UnitId,
                        p.Product.Unit.UnitName,
                        p.SizeId,
                        p.Size.SizeName,
                        p.Product.CategoryId,
                        p.Product.Category.CategoryName,
                        p.Product.Category.ItemType,
                        p.Product.DesignNo,
                        p.Product.DiscountPercentage,
                        p.Product.HSNCode,
                        p.Product.CompanyName,
                        p.ShopId,
                        p.Shop.ShopName,
                    })
                    .First(); // Retrieve the first or default record based on the id

                if (productDetails == null)
                {
                    return NotFound();
                }

                return Ok(productDetails);
            }
            catch (Exception ex)
            {
                // Handle any errors here (e.g., log the error)
                return InternalServerError(ex);
            }
        }

        // Optionally dispose the context to prevent memory leaks (if needed)
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
