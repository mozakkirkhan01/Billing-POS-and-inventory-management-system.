using CrystalDecisions.CrystalReports.Engine;
using Shiv;
using Shiv.DataSet;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web;
using CrystalDecisions.Shared;
using ShivTextile.Models;
using System.IO;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/report")]
    public class ReportController : ApiController
    {
        [HttpPost]
        [Route("ProductBarcode")]
        public ExpandoObject ProductBarcode(List<ProductStock> list)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                ProductDataSet ds = new ProductDataSet();
                DataTable barcodeDataTable = ds.Command;
                var productStocks = (from p1 in dataContext.ProductStocks
                                     join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                                     join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                                     join s1 in dataContext.Sizes on p1.SizeId equals s1.SizeId
                                     join u1 in dataContext.Units on d1.UnitId equals u1.UnitId
                                     where list.Select(x => x.ProductStockId).Contains(p1.ProductStockId)
                                     select new
                                     {
                                         d1.ProductName,
                                         p1.ProductId,
                                         p1.ProductStockId,
                                         p1.StockCode,
                                         p1.SellingPrice,
                                         p1.CostPrice,
                                         p1.MRP,
                                         p1.Quantity,
                                         d1.UnitId,
                                         u1.UnitName,
                                         p1.SizeId,
                                         s1.SizeName,
                                         d1.CategoryId,
                                         c1.CategoryName,
                                         d1.DesignNo,
                                         d1.DiscountPercentage,
                                         d1.HSNCode,
                                         d1.CompanyName,
                                     }).ToList();
                productStocks.ToList().ForEach(x =>
                {
                    decimal DiscountAmount = x.SellingPrice - (x.SellingPrice * x.DiscountPercentage / 100);
                    var bImage = BarCodeGenerator.GetBarCode(x.StockCode.ToString());
                    for (var i = 0; i < x.Quantity; i++)
                    {
                        DataRow bRow = barcodeDataTable.NewRow();
                        bRow["StockCode"] = x.StockCode;
                        bRow["CompanyName"] = x.CompanyName;
                        bRow["SizeName"] = x.SizeName;
                        bRow["DesignNo"] = x.DesignNo;
                        bRow["MRP"] = x.MRP;
                        bRow["SellingPrice"] = x.SellingPrice;
                        bRow["DiscountPercentage"] = x.DiscountPercentage;
                        bRow["DiscountAmount"] = DiscountAmount;
                        bRow["NetAmount"] = x.SellingPrice - DiscountAmount ;
                        bRow["BarCode"] = bImage;
                        barcodeDataTable.Rows.Add(bRow);
                    }
                });

                ReportDocument rp = new ReportDocument();
                rp.Load(HttpContext.Current.Server.MapPath("~/Reports/bar_code_stock.rpt"));
                rp.SetDataSource(ds);
                System.IO.Stream ms = rp.ExportToStream(ExportFormatType.PortableDocFormat);
                if (rp != null)
                {
                    rp.Close();
                    rp.Dispose();
                    GC.Collect();
                }
                ResponseMessage.PDFFile = AppData.ReadFully(ms);
                ResponseMessage.Message = ConstantData.SuccessMessage;
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.Buffer = true;
                HttpContext.Current.Response.ContentType = "application/pdf";
                HttpContext.Current.Response.AddHeader("content-length", ms.Length.ToString());
                HttpContext.Current.Response.BinaryWrite(AppData.ReadFully(ms));
                HttpContext.Current.Response.End();
                
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }
    }
}
