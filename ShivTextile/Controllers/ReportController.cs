using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Newtonsoft.Json;
using Shiv;
using Shiv.DataSet;
using ShivTextile.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShivTextile.Controllers
{
    public class ReportController : Controller
    {
        // GET: Report

        public class BarcodeModel
        {
            public string ShopName { get; set; }
            public string Address { get; set; }
            public string ProductName { get; set; }
            public string CategoryName { get; set; }
            public string SizeName { get; set; }
            public decimal MRP { get; set; }
            public decimal SellingPrice { get; set; }
            public decimal DiscountPercentage { get; set; }
            public decimal DiscountAmount { get; set; }
            public int PrintQuantity { get; set; }
        }

        public class BarcodeFinalModel
        {
            public List<BarcodeModel> BarCodeList { get; set; }
        }

        public ActionResult Index2(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest, "Invalid input.");
            }

            try
            {
                // Step 1: Restore special characters
                var restoredId = AppData.RestoreSpecialCharacter(id);

                // Step 2: Decrypt the data
                var decryptData = CryptoJs.Decrypt(restoredId, CryptoJs.key, CryptoJs.iv);

                // Handle decryption failure
                if (decryptData == "keyError")
                {
                    throw new Exception("Decryption failed due to incorrect key or IV.");
                }

                // Step 3: Log the decrypted data for debugging (Optional)
                System.Diagnostics.Debug.WriteLine("Decrypted Data: " + decryptData);

                // Step 4: Deserialize the data
                //var model = JsonConvert.DeserializeObject<BarcodeFinalModel>(decryptData);
                // If the decrypted data is an array of BarcodeFinalModel objects
                BarcodeFinalModel model = JsonConvert.DeserializeObject<BarcodeFinalModel>(decryptData);

                // Handle case when the model or BarCodeList is empty
                if (model == null)
                {
                    throw new Exception("No barcode data found.");
                }

                // Step 5: Process the barcode data
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                ProductDataSet ds = new ProductDataSet();
                DataTable barcodeDataTable = ds.Command;

                model.BarCodeList.ForEach(x =>
                {
                    var bImage = BarCodeGenerator.GetBarCode(x.ProductName); // Assuming this method generates barcode images
                    for (var i = 0; i < x.PrintQuantity; i++)
                    {
                        var bRow = barcodeDataTable.NewRow();
                        bRow["ShopName"] = "SHIMLA DRESS COLLECTION";
                        bRow["Address"] = "Meghdoot Market, Phusro";
                        bRow["ProductName"] = x.ProductName;
                        //bRow["CategoryName"] = x.CategoryName;
                        bRow["SizeName"] = x.SizeName;
                        //bRow["MRP"] = x.MRP.ToString("#,0");
                        bRow["SellingPrice"] = x.MRP.ToString("#,0");
                        bRow["DiscountPercentage"] = $"{x.DiscountPercentage:0} % OFF";
                        //bRow["DiscountAmount"] = x.DiscountAmount;
                        bRow["BarCode"] = bImage;
                        barcodeDataTable.Rows.Add(bRow);
                    }
                });

                // Step 6: Generate the report and send it as PDF
                using (var rp = new ReportDocument())
                {
                    rp.Load(Server.MapPath("~/Reports/NewSale_A4_BarCode.rpt"));
                    rp.SetDataSource(ds);
                    using (var ms = rp.ExportToStream(ExportFormatType.PortableDocFormat))
                    {
                        Response.Clear();
                        Response.Buffer = true;
                        Response.ContentType = "application/pdf";
                        Response.AddHeader("content-length", ms.Length.ToString());
                        Response.BinaryWrite(AppData.ReadFully(ms));
                        Response.End();
                    }
                }
            }
            catch (JsonException jsonEx)
            {
                // Step 7: Handle deserialization errors
                System.Diagnostics.Debug.WriteLine("JSON Deserialization Error: " + jsonEx.Message);
                ViewBag.Message = "Error deserializing the data.";
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.InternalServerError, jsonEx.Message);
            }
            catch (Exception ex)
            {
                // Step 8: Handle general errors
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
                ViewBag.Message = ex.Message;
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.InternalServerError, ex.Message);
            }

            return View();
        }
        public ActionResult Index1(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest, "Invalid input.");
            }

            try
            {
                // Step 1: Restore special characters
                var restoredId = AppData.RestoreSpecialCharacter(id);

                // Step 2: Decrypt the data
                var decryptData = CryptoJs.Decrypt(restoredId, CryptoJs.key, CryptoJs.iv);

                // Handle decryption failure
                if (decryptData == "keyError")
                {
                    throw new Exception("Decryption failed due to incorrect key or IV.");
                }

                // Step 3: Log the decrypted data for debugging (Optional)
                System.Diagnostics.Debug.WriteLine("Decrypted Data: " + decryptData);

                // Step 4: Deserialize the data
                //var model = JsonConvert.DeserializeObject<BarcodeFinalModel>(decryptData);
                // If the decrypted data is an array of BarcodeFinalModel objects
                BarcodeFinalModel model = JsonConvert.DeserializeObject<BarcodeFinalModel>(decryptData);

                // Handle case when the model or BarCodeList is empty
                if (model == null)
                {
                    throw new Exception("No barcode data found.");
                }

                // Step 5: Process the barcode data
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                ProductDataSet ds = new ProductDataSet();
                DataTable barcodeDataTable = ds.Command;

                model.BarCodeList.ForEach(x =>
                {
                    var bImage = BarCodeGenerator.GetBarCode(x.ProductName); // Assuming this method generates barcode images
                    for (var i = 0; i < x.PrintQuantity; i++)
                    {
                        var bRow = barcodeDataTable.NewRow();
                        bRow["ShopName"] = "SHIMLA DRESS COLLECTION";
                        bRow["Address"] = "Meghdoot Market, Phusro";
                        bRow["ProductName"] = x.ProductName;
                        //bRow["CategoryName"] = x.CategoryName;
                        bRow["SizeName"] = x.SizeName;
                        //bRow["MRP"] = x.MRP.ToString("#,0");
                        bRow["SellingPrice"] = x.MRP.ToString("#,0");
                        bRow["DiscountPercentage"] = $"{x.DiscountPercentage:0} % OFF";
                        //bRow["DiscountAmount"] = x.DiscountAmount;
                        bRow["BarCode"] = bImage;
                        barcodeDataTable.Rows.Add(bRow);
                    }
                });

                // Step 6: Generate the report and send it as PDF
                using (var rp = new ReportDocument())
                {
                    rp.Load(Server.MapPath("~/Reports/salebar_code_stock .rpt"));
                    rp.SetDataSource(ds);
                    using (var ms = rp.ExportToStream(ExportFormatType.PortableDocFormat))
                    {
                        Response.Clear();
                        Response.Buffer = true;
                        Response.ContentType = "application/pdf";
                        Response.AddHeader("content-length", ms.Length.ToString());
                        Response.BinaryWrite(AppData.ReadFully(ms));
                        Response.End();
                    }
                }
            }
            catch (JsonException jsonEx)
            {
                // Step 7: Handle deserialization errors
                System.Diagnostics.Debug.WriteLine("JSON Deserialization Error: " + jsonEx.Message);
                ViewBag.Message = "Error deserializing the data.";
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.InternalServerError, jsonEx.Message);
            }
            catch (Exception ex)
            {
                // Step 8: Handle general errors
                System.Diagnostics.Debug.WriteLine("Error: " + ex.Message);
                ViewBag.Message = ex.Message;
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.InternalServerError, ex.Message);
            }

            return View();
        }




        //public ActionResult Index1(string id)
        //{
        //    try
        //    {
        //        var decryptData = CryptoJs.Decrypt(AppData.RestoreSpecialCharacter(id), CryptoJs.key, CryptoJs.iv);
        //        List<BarcodeFinalModel> model = JsonConvert.DeserializeObject<List<BarcodeFinalModel>>(decryptData);

        //        ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
        //        ProductDataSet ds = new ProductDataSet();
        //        DataTable barcodeDataTable = ds.Command;

        //        model.BarCodeList.ForEach(x =>
        //        {
        //            var bImage = BarCodeGenerator.GetBarCode(x.ProductName.ToString());
        //            for (var i = 0; i < x.PrintQuantity; i++)
        //            {
        //                DataRow bRow = barcodeDataTable.NewRow();

        //                //bRow["StockCode"] = x.StockCode;
        //                bRow["ProductName"] = x.ProductName;
        //                bRow["CategoryName"] = x.CategoryName;
        //                bRow["SizeName"] = x.SizeName;
        //                //bRow["Address"] = x.Address;
        //                bRow["MRP"] = x.MRP.ToString("#,0");
        //                bRow["SellingPrice"] = x.SellingPrice.ToString("#,0");
        //                bRow["DiscountPercentage"] = x.DiscountPercentage.ToString("#,0") + " % OFF";
        //                bRow["DiscountAmount"] = x.DiscountAmount;
        //                bRow["BarCode"] = bImage;
        //                barcodeDataTable.Rows.Add(bRow);
        //            }
        //        });

        //        ReportDocument rp = new ReportDocument();
        //        rp.Load(Server.MapPath("~/Reports/bar_code_stock.rpt"));
        //        rp.SetDataSource(ds);
        //        System.IO.Stream ms = rp.ExportToStream(ExportFormatType.PortableDocFormat);

        //        if (rp != null)
        //        {
        //            rp.Close();
        //            rp.Dispose();
        //            GC.Collect();
        //        }

        //        Response.Clear();
        //        Response.Buffer = true;
        //        Response.ContentType = "application/pdf";
        //        Response.AddHeader("content-length", ms.Length.ToString());
        //        Response.BinaryWrite(AppData.ReadFully(ms));
        //        Response.End();
        //    }
        //    catch (Exception ex)
        //    {
        //        ViewBag.Message = ex.Message;
        //    }

        //    return View();
        //}
        public ActionResult PrintGRBill(string id)
        {
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                ReturnDataSet ds = new ReturnDataSet();
                DataTable shopDataTable = ds.Shop;
                DataTable supplierDataTable = ds.SupplierDetail;
                DataTable returnProduct = ds.ReturnProduct;

                var employeeId = dataContext.GrSuppliers.First(s => s.GrSupplierId == Convert.ToInt32(id)).GrBy;
                var shopId = dataContext.Employees.First(e => e.EmployeeId == employeeId).ShopId;

                var shop = (from s in dataContext.Shops
                            where s.ShopId == shopId
                            select new
                            {
                                s.ShopName,
                                s.Address,
                                s.ContactNo,
                                s.GstIN
                            }).First();

                DataRow shRow = shopDataTable.NewRow();
                shRow["ShopName"] = shop.ShopName;
                shRow["Address"] = shop.Address;
                shRow["ContactNo"] = shop.ContactNo;
                shRow["GstIN"] = shop.GstIN;
                shopDataTable.Rows.Add(shRow);

                var x = (from gs in dataContext.GrSuppliers
                         join s in dataContext.Suppliers on gs.SupplierId equals s.SupplierId
                         where gs.GrSupplierId == Convert.ToInt32(id)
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

                         }).First();


                var y = (from g in dataContext.GrProductDetails
                         join gs in dataContext.GrSuppliers on g.GrSupplierId equals gs.GrSupplierId
                         where g.GrSupplierId == Convert.ToInt32(id)
                         select new
                         {
                             g.CategoryName,
                             g.ProductName,
                             g.CostPrice,
                             g.Rate,
                             g.Quantity,
                             g.DiscountPercentage,
                             g.TaxableAmount,
                             g.GstPercentage,
                             g.SGSTAmount,
                             g.CGSTAmount,
                             g.IGSTAmount,
                             g.GrossAmount,
                         }).ToList();
                y.ForEach(y1 =>
                {
                    DataRow sRow = returnProduct.NewRow();
                    sRow["CategoryName"] = y1.CategoryName;
                    sRow["ProductName"] = y1.ProductName;
                    sRow["CostPrice"] = (y1.Rate ?? 0).ToString("#,0.00");
                    //sRow["CostPrice"] = y1.CostPrice.ToString("#,0.00");
                    sRow["Quantity"] = y1.Quantity;
                    sRow["DiscountPercentage"] = y1.DiscountPercentage;
                    sRow["TaxableAmount"] = y1.TaxableAmount.ToString("#,0.00");
                    sRow["GSTPercentage"] = y1.GstPercentage.ToString("#,0.00");
                    sRow["CGSTAmount"] = y1.CGSTAmount.ToString("#,0.00");
                    sRow["SGSTAmount"] = y1.SGSTAmount.ToString("#,0.00");
                    sRow["IGSTAmount"] = y1.IGSTAmount.ToString("#,0.00");
                    sRow["GrossAmount"] = y1.GrossAmount.ToString("#,0.00");
                    returnProduct.Rows.Add(sRow);
                });

                DataRow bRow = supplierDataTable.NewRow();
                bRow["GrCode"] = x.GrCode;
                bRow["GrDate"] = x.GrDate;
                bRow["CompanyName"] = x.CompanyName;
                bRow["FullAddress"] = x.FullAddress;
                bRow["MobileNo"] = x.MobileNo;
                bRow["GSTNo"] = x.GSTNo;
                bRow["TotalTaxableAmount"] = x.TotalTaxableAmount.ToString("#,0.00");
                bRow["TotalGSTAmount"] = x.TotalGSTAmount.ToString("#,0.00");
                bRow["TotalAmount"] = x.TotalAmount.ToString("#,0.00");
                bRow["TotalQuantity"] = x.TotalQuantity.ToString("#,0.00");


                supplierDataTable.Rows.Add(bRow);

                ReportDocument rp = new ReportDocument();
                rp.Load(Server.MapPath("~/Reports/GRBill.rpt"));
                rp.SetDataSource(ds);
                System.IO.Stream ms = rp.ExportToStream(ExportFormatType.PortableDocFormat);
                if (rp != null)
                {
                    rp.Close();
                    rp.Dispose();
                    GC.Collect();
                }
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", ms.Length.ToString());
                Response.BinaryWrite(AppData.ReadFully(ms));
                Response.End();

            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
            }
            return View();
        }
        public ActionResult NewIndex(string id)
        {
            try
            {
                var list = id.Split('-').ToList();
                var ids = list[0].Split('_').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
                var Qty = list[1].Split('_').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                ProductDataSet ds = new ProductDataSet();
                DataTable barcodeDataTable = ds.Command;
                int j = 0;
                ids.ForEach(x1 =>
                {
                    var x = (from p1 in dataContext.ProductStocks
                             join s2 in dataContext.Shops on p1.ShopId equals s2.ShopId
                             join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                             join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                             join s1 in dataContext.Sizes on p1.SizeId equals s1.SizeId
                             join u1 in dataContext.Units on d1.UnitId equals u1.UnitId
                             where x1 == p1.ProductStockId.ToString()
                             select new
                             {
                                 d1.ProductName,
                                 p1.StockCode,
                                 p1.SellingPrice,
                                 p1.MRP,
                                 u1.UnitName,
                                 s1.SizeName,
                                 c1.CategoryName,
                                 d1.DesignNo,
                                 d1.DiscountPercentage,
                                 d1.HSNCode,
                                 d1.CompanyName,
                                 s2.ShopName,
                                 s2.Address
                             }).First();

                    decimal DiscountAmount = (x.SellingPrice * x.DiscountPercentage / 100);
                    var bImage = BarCodeGenerator.GetBarCode(x.StockCode.ToString());
                    for (var i = 0; i < Convert.ToInt32(Qty[j]); i++)
                    {
                        DataRow bRow = barcodeDataTable.NewRow();
                        bRow["StockCode"] = x.StockCode;
                        bRow["CompanyName"] = x.CompanyName;
                        bRow["ProductName"] = x.ProductName;
                        bRow["CategoryName"] = x.CategoryName;
                        bRow["SizeName"] = x.SizeName;
                        bRow["DesignNo"] = x.DesignNo;
                        bRow["ShopName"] = x.ShopName;
                        bRow["Address"] = x.Address;
                        bRow["MRP"] = x.MRP.ToString("#,0");
                        bRow["SellingPrice"] = x.SellingPrice.ToString("#,0");
                        bRow["DiscountPercentage"] = x.DiscountPercentage.ToString("#,0") + " % OFF";
                        bRow["DiscountAmount"] = DiscountAmount;
                        bRow["NetAmount"] = (Math.Round((x.SellingPrice - DiscountAmount))).ToString("#,0");
                        bRow["BarCode"] = bImage;
                        barcodeDataTable.Rows.Add(bRow);
                    }
                    j += 1;
                });

                ReportDocument rp = new ReportDocument();
                rp.Load(Server.MapPath("~/Reports/New_A4_BarCode.rpt"));
                rp.SetDataSource(ds);
                System.IO.Stream ms = rp.ExportToStream(ExportFormatType.PortableDocFormat);
                if (rp != null)
                {
                    rp.Close();
                    rp.Dispose();
                    GC.Collect();
                }
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", ms.Length.ToString());
                Response.BinaryWrite(AppData.ReadFully(ms));
                Response.End();
            }
            catch (Exception ex)
            {
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.Write("Error generating barcode PDF: " + ex.Message);
                Response.End();
                return null;
            }
            return View();
        }
        public ActionResult Index(string id)
        {
            try
            {
                var list = id.Split('-').ToList();
                var ids = list[0].Split('_').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
                var Qty = list[1].Split('_').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                ProductDataSet ds = new ProductDataSet();
                DataTable barcodeDataTable = ds.Command;
                DataTable shopDataTable = ds.Shop;

                //var employeeId = dataContext.ProductStocks.Where(s => s.ProductStockId == Convert.ToInt32(id)).ToList();
                //var shopId = dataContext.Employees.First(e => e.EmployeeId == employeeId).ShopId;

                //var shop = (from s in dataContext.Shops
                //            where s.ShopId == shopId
                //            select new
                //            {
                //                s.ShopName,
                //                s.Address,
                //                s.ContactNo,
                //                s.GstIN
                //            }).First();

                //DataRow shRow = shopDataTable.NewRow();
                //shRow["ShopName"] = shop.ShopName;
                //shRow["Address"] = shop.Address;
                //shRow["ContactNo"] = shop.ContactNo;
                //shRow["GstIN"] = shop.GstIN;
                //shopDataTable.Rows.Add(shRow);

                int j = 0;
                ids.ForEach(x1 =>
                {
                    var x = (from p1 in dataContext.ProductStocks
                             join s2 in dataContext.Shops on p1.ShopId equals s2.ShopId
                             join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                             join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                             join s1 in dataContext.Sizes on p1.SizeId equals s1.SizeId
                             join u1 in dataContext.Units on d1.UnitId equals u1.UnitId
                             where x1 == p1.ProductStockId.ToString()
                             select new
                             {
                                 d1.ProductName,
                                 p1.StockCode,
                                 p1.SellingPrice,
                                 p1.MRP,
                                 u1.UnitName,
                                 s1.SizeName,
                                 c1.CategoryName,
                                 d1.DesignNo,
                                 d1.DiscountPercentage,
                                 d1.HSNCode,
                                 d1.CompanyName,
                                 s2.ShopName,
                                 s2.Address
                             }).First();

                    decimal DiscountAmount = (x.SellingPrice * x.DiscountPercentage / 100);
                    var bImage = BarCodeGenerator.GetBarCode(x.StockCode.ToString());
                    for (var i = 0; i < Convert.ToInt32(Qty[j]); i++)
                    {
                        DataRow bRow = barcodeDataTable.NewRow();
                        bRow["StockCode"] = x.StockCode;
                        bRow["CompanyName"] = x.CompanyName;
                        bRow["ProductName"] = x.ProductName;
                        bRow["CategoryName"] = x.CategoryName;
                        bRow["SizeName"] = x.SizeName;
                        bRow["DesignNo"] = x.DesignNo;
                        bRow["ShopName"] = x.ShopName;
                        bRow["Address"] = x.Address;
                        bRow["MRP"] = x.MRP.ToString("#,0");
                        bRow["SellingPrice"] = x.SellingPrice.ToString("#,0");
                        bRow["DiscountPercentage"] = x.DiscountPercentage.ToString("#,0") + " % OFF";
                        bRow["DiscountAmount"] = DiscountAmount;
                        bRow["NetAmount"] = (Math.Round((x.SellingPrice - DiscountAmount))).ToString("#,0");
                        bRow["BarCode"] = bImage;
                        barcodeDataTable.Rows.Add(bRow);
                    }
                    j += 1;
                });

                ReportDocument rp = new ReportDocument();
                rp.Load(Server.MapPath("~/Reports/bar_code_stock.rpt"));
                rp.SetDataSource(ds);
                System.IO.Stream ms = rp.ExportToStream(ExportFormatType.PortableDocFormat);
                if (rp != null)
                {
                    rp.Close();
                    rp.Dispose();
                    GC.Collect();
                }
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", ms.Length.ToString());
                Response.BinaryWrite(AppData.ReadFully(ms));
                Response.End();

            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
            }
            return View();
        }

        public ActionResult DirectSellInvoice(string id)
        {
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                SellDataSet ds = new SellDataSet();
                DataTable shopDataTable = ds.Shop;
                DataTable sellDataTable = ds.Sell;
                DataTable returnProductDataTable = ds.ReturnProductDataset;
                DataTable sellProductDataTable = ds.SellProductDataset;

                var employeeId = dataContext.DirectSells.First(s => s.DirectSellId == Convert.ToInt32(id)).CreatedBy;
                var shopId = dataContext.Employees.First(e => e.EmployeeId == employeeId).ShopId;

                var shop = (from s in dataContext.Shops
                            where s.ShopId == shopId
                            select new
                            {
                                s.ShopName,
                                s.Address,
                                s.ContactNo,
                                s.GstIN
                            }).First();

                DataRow shRow = shopDataTable.NewRow();
                shRow["ShopName"] = shop.ShopName;
                shRow["Address"] = shop.Address;
                shRow["ContactNo"] = shop.ContactNo;
                shRow["GstIN"] = shop.GstIN;
                shopDataTable.Rows.Add(shRow);

                var x = (from s in dataContext.DirectSells
                             //join i1 in dataContext.SellProducts on s.SellId equals i1.SellId

                         where s.DirectSellId == Convert.ToInt32(id)
                         select new
                         {
                             s.DirectSellId,
                             s.InvoiceNo,
                             s.InvoiceDate,
                             s.CustomerName,
                             s.GstNo,
                             s.MobileNo,
                             s.NetAmount,
                             s.DiscountAmount,
                             s.CGSTAmount,
                             s.SGSTAmount,
                             s.IGSTAmount,
                             s.GrandTotal,
                             s.RoundOff

                         }).First();


                decimal TotalSellQuantity = 0;
                var y = (from s in dataContext.DirectSells
                         join i in dataContext.DirectSellProducts on s.DirectSellId equals i.DirectSellId

                         where s.DirectSellId == Convert.ToInt32(id)
                         select new
                         {
                             s.DirectSellId,
                             i.DirectSellProductId,
                             i.ProductName,
                             i.Quantity,
                             i.SellingPrice,
                             i.GSTPercentage,
                             i.GrossAmount,
                             i.DiscountPercentage,
                             NetAmount = i.GrossAmount / i.Quantity
                         }).ToList();
                y.ForEach(y1 =>
                {
                    DataRow sRow = sellProductDataTable.NewRow();
                    sRow["ProductName"] = y1.ProductName;
                    sRow["Quantity"] = y1.Quantity;
                    sRow["SellingPrice"] = y1.SellingPrice.ToString("#,0.00");
                    sRow["GSTPercentage"] = y1.GSTPercentage.ToString("#,0.00");
                    sRow["GrossAmount"] = y1.GrossAmount.ToString("#,0.00");
                    sRow["DiscountPercentage"] = y1.DiscountPercentage.ToString("#,0.00");
                    sRow["NetAmount"] = y1.NetAmount.ToString("#,0.00");
                    sellProductDataTable.Rows.Add(sRow);

                    if (y1.Quantity - Math.Floor(y1.Quantity) > 0)
                        TotalSellQuantity += 1;
                    else
                        TotalSellQuantity += y1.Quantity;
                });

                DataRow bRow = sellDataTable.NewRow();
                bRow["InvoiceNo"] = x.InvoiceNo;
                bRow["InvoiceDate"] = x.InvoiceDate;
                bRow["CustomerName"] = x.CustomerName;
                bRow["MobileNo"] = x.MobileNo;
                bRow["GstNo"] = x.GstNo;
                bRow["SellQuantity"] = TotalSellQuantity;
                bRow["CGSTAmount"] = x.CGSTAmount.ToString("#,0.00");
                bRow["SGSTAmount"] = x.SGSTAmount.ToString("#,0.00");
                bRow["IGSTAmount"] = x.IGSTAmount.ToString("#,0.00");
                bRow["DiscountAmount"] = x.DiscountAmount.ToString("#,0.00");
                bRow["SellAmount"] = x.NetAmount.ToString("#,0.00");
                bRow["NetAmount"] = x.GrandTotal.ToString("#,0.00");
                bRow["RoundOff"] = "0.00";

                sellDataTable.Rows.Add(bRow);

                ReportDocument rp = new ReportDocument();
                rp.Load(Server.MapPath("~/Reports/directselling_invoice.rpt"));
                rp.SetDataSource(ds);
                System.IO.Stream ms = rp.ExportToStream(ExportFormatType.PortableDocFormat);
                if (rp != null)
                {
                    rp.Close();
                    rp.Dispose();
                    GC.Collect();
                }
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", ms.Length.ToString());
                Response.BinaryWrite(AppData.ReadFully(ms));
                Response.End();

            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
            }
            return View();
        }
        public ActionResult DirectSellInvoice1(string id)
        {
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                SqlConnection connection = new SqlConnection(dataContext.Connection.ConnectionString);
                var sell = dataContext.DirectSells.First(x => x.DirectSellId == Convert.ToInt32(id));
                //List<string> productStockIds = dataContext.SellProducts.Where(x => x.SellId == sell.SellId).Select(x => x.ProductStockId.ToString()).ToList();

                DataSet ds = new DataSet();
                DataTable EmployeeDataTable = new DataTable("Employee");
                SqlCommand cmd = new SqlCommand("select * from Employee where EmployeeId = '" + sell.EmployeeId + "'", connection);
                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(EmployeeDataTable);
                ds.Tables.Add(EmployeeDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable sellDataTable = new DataTable("DirectSell");
                cmd = new SqlCommand("select * from DirectSell where DirectSellId = '" + id + "'", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(sellDataTable);
                ds.Tables.Add(sellDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable SellProductDataTable = new DataTable("DirectSellProduct");
                cmd = new SqlCommand("select * from DirectSellProduct where DirectSellId = '" + id + "'", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(SellProductDataTable);
                ds.Tables.Add(SellProductDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                ReportDocument rp = new ReportDocument();
                rp.Load(Server.MapPath("~/Reports/directselling_invoice.rpt"));
                rp.SetDataSource(ds);
                System.IO.Stream ms = rp.ExportToStream(ExportFormatType.PortableDocFormat);
                if (rp != null)
                {
                    rp.Close();
                    rp.Dispose();
                    GC.Collect();
                }
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", ms.Length.ToString());
                Response.BinaryWrite(AppData.ReadFully(ms));
                Response.End();

            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
            }
            return View();
        }

        public ActionResult ExchangeDirectSellInvoice(string id)
        {
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                SellDataSet ds = new SellDataSet();
                DataTable shopDataTable = ds.Shop;
                DataTable sellDataTable = ds.Sell;
                DataTable returnProductDataTable = ds.ReturnProductDataset;
                DataTable sellProductDataTable = ds.SellProductDataset;

                var employeeId = dataContext.DirectSells.First(s => s.DirectSellId == Convert.ToInt32(id)).CreatedBy;
                var shopId = dataContext.Employees.First(e => e.EmployeeId == employeeId).ShopId;

                var shop = (from s in dataContext.Shops
                            where s.ShopId == shopId
                            select new
                            {
                                s.ShopName,
                                s.Address,
                                s.ContactNo,
                                s.GstIN
                            }).First();

                DataRow shRow = shopDataTable.NewRow();
                shRow["ShopName"] = shop.ShopName;
                shRow["Address"] = shop.Address;
                shRow["ContactNo"] = shop.ContactNo;
                shRow["GstIN"] = shop.GstIN;
                shopDataTable.Rows.Add(shRow);

                var x = (from s in dataContext.DirectSells
                             //join i in dataContext.SellProducts on s.SellId equals i.SellId
                         join s1 in dataContext.ReturnDirectSells on s.DirectSellId equals s1.NewDirectSellId
                         join s2 in dataContext.DirectSells on s1.DirectSellId equals s2.DirectSellId
                         join i1 in dataContext.DirectSellProducts on s1.DirectSellProductId equals i1.DirectSellProductId

                         where s.DirectSellId == Convert.ToInt32(id)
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
                             s.DiscountAmount,
                             s.CGSTAmount,
                             s.SGSTAmount,
                             s.IGSTAmount
                         }).First();
                var ReturnAmounts = (from s in dataContext.ReturnDirectSells
                                     where s.NewDirectSellId == Convert.ToInt32(id)
                                     select new { s.GrossAmount }).ToList();

                decimal ReturnAmt = ReturnAmounts.Sum(k => k.GrossAmount);

                decimal TotalSellQuantity = 0;
                var y = (from s in dataContext.DirectSells
                         join i in dataContext.DirectSellProducts on s.DirectSellId equals i.DirectSellId

                         where s.DirectSellId == Convert.ToInt32(id)
                         select new
                         {
                             s.DirectSellId,
                             i.DirectSellProductId,
                             i.ProductName,
                             i.Quantity,
                             i.SellingPrice,
                             i.GSTPercentage,
                             i.GrossAmount,
                             i.DiscountPercentage,
                             NetAmount = i.GrossAmount / i.Quantity
                         }).ToList();
                y.ForEach(y1 =>
                {
                    DataRow sRow = sellProductDataTable.NewRow();
                    sRow["ProductName"] = y1.ProductName;
                    sRow["Quantity"] = y1.Quantity;
                    sRow["SellingPrice"] = y1.SellingPrice.ToString("#,0.00");
                    sRow["GSTPercentage"] = y1.GSTPercentage.ToString("#,0.00");
                    sRow["GrossAmount"] = y1.GrossAmount.ToString("#,0.00");
                    sRow["DiscountPercentage"] = y1.DiscountPercentage.ToString("#,0.00");
                    sRow["NetAmount"] = y1.NetAmount.ToString("#,0.00");
                    sellProductDataTable.Rows.Add(sRow);
                    if (y1.Quantity - Math.Floor(y1.Quantity) > 0)
                        TotalSellQuantity += 1;
                    else
                        TotalSellQuantity += y1.Quantity;
                });

                DataRow bRow = sellDataTable.NewRow();
                bRow["InvoiceNo"] = x.InvoiceNo;
                bRow["InvoiceDate"] = x.InvoiceDate;
                bRow["CustomerName"] = x.CustomerName;
                bRow["MobileNo"] = x.MobileNo;
                bRow["OldInvoiceNo"] = x.OldInvoiceNo;
                bRow["SellQuantity"] = TotalSellQuantity;
                bRow["CGSTAmount"] = x.CGSTAmount.ToString("#,0.00");
                bRow["SGSTAmount"] = x.SGSTAmount.ToString("#,0.00");
                bRow["IGSTAmount"] = x.IGSTAmount.ToString("#,0.00");
                bRow["DiscountAmount"] = x.DiscountAmount.ToString("#,0.00");
                bRow["SellAmount"] = x.SellAmount.ToString("#,0.00");
                bRow["ReturnAmount"] = ReturnAmt.ToString("#,0.00");
                bRow["NetAmount"] = (x.SellAmount - ReturnAmt).ToString("#,0.00");
                bRow["RoundOff"] = "0.00";
                //bRow["RoundOff"] = (((x.SellAmount - ReturnAmt) - Math.Round(x.SellAmount - ReturnAmt))).ToString("#,0.00");

                sellDataTable.Rows.Add(bRow);

                var z = (from s in dataContext.ReturnDirectSells
                         where s.NewDirectSellId == Convert.ToInt32(id)
                         select new
                         {
                             s.DirectSellId,
                             s.DirectSellProductId,
                             s.ProductName,
                             Quantity = s.ReturnQuantity,
                             s.SellingPrice,
                             s.GSTPercentage,
                             s.GrossAmount,
                             s.DiscountPercentage,
                             NetAmount = s.GrossAmount / s.ReturnQuantity

                         }).ToList();

                z.ForEach(z1 =>
                {
                    DataRow rRow = returnProductDataTable.NewRow();
                    rRow["ProductName"] = z1.ProductName;
                    rRow["Quantity"] = z1.Quantity;
                    rRow["SellingPrice"] = z1.SellingPrice.ToString("#,0.00");
                    rRow["GSTPercentage"] = z1.GSTPercentage.ToString("#,0.00");
                    rRow["GrossAmount"] = z1.GrossAmount.ToString("#,0.00");
                    rRow["DiscountPercentage"] = z1.DiscountPercentage.ToString("#,0.00");
                    rRow["NetAmount"] = z1.NetAmount.ToString("#,0.00");
                    returnProductDataTable.Rows.Add(rRow);
                });
                ReportDocument rp = new ReportDocument();
                rp.Load(Server.MapPath("~/Reports/newDirectselling_invoice.rpt"));
                rp.SetDataSource(ds);
                System.IO.Stream ms = rp.ExportToStream(ExportFormatType.PortableDocFormat);
                if (rp != null)
                {
                    rp.Close();
                    rp.Dispose();
                    GC.Collect();
                }
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", ms.Length.ToString());
                Response.BinaryWrite(AppData.ReadFully(ms));
                Response.End();

            }
            catch (Exception ex)
            {
                Response.Clear();
                Response.ContentType = "text/plain";
                Response.Write("Error generating invoice PDF: " + ex.Message);
                Response.End();
                return null;
                //ViewBag.Message = ex.Message;
                //return View("ExchangeDirectSellInvoice");
            }
            return View();
        }
        public ActionResult ExchangeSellInvoice(string id)
        {
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                SellDataSet ds = new SellDataSet();
                DataTable shopDataTable = ds.Shop;
                DataTable sellDataTable = ds.Sell;
                DataTable returnProductDataTable = ds.ReturnProductDataset;
                DataTable sellProductDataTable = ds.SellProductDataset;

                var employeeId = dataContext.Sells.First(s => s.SellId == Convert.ToInt32(id)).CreatedBy;
                var shopId = dataContext.Employees.First(e => e.EmployeeId == employeeId).ShopId;

                var shop = (from s in dataContext.Shops
                            where s.ShopId == shopId
                            select new
                            {
                                s.ShopName,
                                s.Address,
                                s.ContactNo,
                                s.GstIN
                            }).First();

                DataRow shRow = shopDataTable.NewRow();
                shRow["ShopName"] = shop.ShopName;
                shRow["Address"] = shop.Address;
                shRow["ContactNo"] = shop.ContactNo;
                shRow["GstIN"] = shop.GstIN;
                shopDataTable.Rows.Add(shRow);

                var x = (from s in dataContext.Sells
                             //join i in dataContext.SellProducts on s.SellId equals i.SellId
                         join s1 in dataContext.ReturnProducts on s.SellId equals s1.NewSellId
                         join s2 in dataContext.Sells on s1.SellId equals s2.SellId
                         join i1 in dataContext.SellProducts on s1.SellProductId equals i1.SellProductId

                         where s.SellId == Convert.ToInt32(id)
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
                             s.DiscountAmount,
                             s.CGSTAmount,
                             s.SGSTAmount,
                             s.IGSTAmount
                             //ReturnAmount = s2.GrandTotal,
                             //NetAmount = s.GrandTotal - s2.GrandTotal,
                             //SellQuantity = i.Quantity,
                             //ReturnQuantity = i1.Quantity 
                         }).First();
                var ReturnAmounts = (from s in dataContext.ReturnProducts
                                     join p1 in dataContext.ProductStocks on s.ProductStockId equals p1.ProductStockId
                                     join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                                     join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                                     join s1 in dataContext.Sizes on p1.SizeId equals s1.SizeId
                                     join u1 in dataContext.Units on d1.UnitId equals u1.UnitId
                                     where s.NewSellId == Convert.ToInt32(id)
                                     select new { s.GrossAmount }).ToList();

                decimal ReturnAmt = ReturnAmounts.Sum(k => k.GrossAmount);
                //decimal SellQuantity = dataContext.SellProducts.Where(a => a.SellId == x.SellId).Sum(b => b.Quantity);
                //decimal ReturnQuantity = dataContext.SellProducts.Where(a => a.SellId == x.ReturnSellId).Sum(b => b.Quantity);
                //var bImage = BarCodeGenerator.GetBarCode(x.StockCode.ToString());

                decimal TotalSellQuantity = 0;
                var y = (from s in dataContext.Sells
                         join i in dataContext.SellProducts on s.SellId equals i.SellId
                         join p1 in dataContext.ProductStocks on i.ProductStockId equals p1.ProductStockId
                         join s2 in dataContext.Shops on p1.ShopId equals s2.ShopId
                         join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                         join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                         join s1 in dataContext.Sizes on p1.SizeId equals s1.SizeId
                         join u1 in dataContext.Units on d1.UnitId equals u1.UnitId

                         where s.SellId == Convert.ToInt32(id)
                         select new
                         {
                             s.SellId,
                             i.SellProductId,
                             d1.ProductName,
                             p1.StockCode,
                             d1.DesignNo,
                             c1.CategoryName,
                             i.Quantity,
                             u1.UnitName,
                             i.SellingPrice,
                             i.GSTPercentage,
                             i.GrossAmount,
                             i.DiscountPercentage,
                             NetAmount = i.GrossAmount / i.Quantity
                         }).ToList();
                y.ForEach(y1 =>
                {
                    DataRow sRow = sellProductDataTable.NewRow();
                    sRow["ProductName"] = y1.ProductName;
                    sRow["StockCode"] = y1.StockCode;
                    sRow["DesignNo"] = y1.DesignNo;
                    sRow["CategoryName"] = y1.CategoryName;
                    sRow["Quantity"] = y1.Quantity;
                    sRow["UnitName"] = y1.UnitName;
                    sRow["SellingPrice"] = y1.SellingPrice.ToString("#,0.00");
                    sRow["GSTPercentage"] = y1.GSTPercentage.ToString("#,0.00");
                    sRow["GrossAmount"] = y1.GrossAmount.ToString("#,0.00");
                    sRow["DiscountPercentage"] = y1.DiscountPercentage.ToString("#,0.00");
                    sRow["NetAmount"] = y1.NetAmount.ToString("#,0.00");
                    sellProductDataTable.Rows.Add(sRow);
                    if (y1.Quantity - Math.Floor(y1.Quantity) > 0)
                        TotalSellQuantity += 1;
                    else
                        TotalSellQuantity += y1.Quantity;
                });

                DataRow bRow = sellDataTable.NewRow();
                bRow["InvoiceNo"] = x.InvoiceNo;
                bRow["InvoiceDate"] = x.InvoiceDate;
                bRow["CustomerName"] = x.CustomerName;
                bRow["MobileNo"] = x.MobileNo;
                bRow["OldInvoiceNo"] = x.OldInvoiceNo;
                bRow["SellQuantity"] = TotalSellQuantity;
                bRow["CGSTAmount"] = x.CGSTAmount.ToString("#,0.00");
                bRow["SGSTAmount"] = x.SGSTAmount.ToString("#,0.00");
                bRow["IGSTAmount"] = x.IGSTAmount.ToString("#,0.00");
                bRow["DiscountAmount"] = x.DiscountAmount.ToString("#,0.00");
                bRow["SellAmount"] = x.SellAmount.ToString("#,0.00");
                bRow["ReturnAmount"] = ReturnAmt.ToString("#,0.00");
                bRow["NetAmount"] = (x.SellAmount - ReturnAmt).ToString("#,0.00");
                bRow["RoundOff"] = "0.00";
                //bRow["RoundOff"] = (((x.SellAmount - ReturnAmt) - Math.Round(x.SellAmount - ReturnAmt))).ToString("#,0.00");

                sellDataTable.Rows.Add(bRow);

                var z = (from s in dataContext.ReturnProducts
                         join p1 in dataContext.ProductStocks on s.ProductStockId equals p1.ProductStockId
                         join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                         join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                         join s1 in dataContext.Sizes on p1.SizeId equals s1.SizeId
                         join u1 in dataContext.Units on d1.UnitId equals u1.UnitId
                         where s.NewSellId == Convert.ToInt32(id)
                         select new
                         {
                             s.SellId,
                             s.SellProductId,
                             d1.ProductName,
                             p1.StockCode,
                             d1.DesignNo,
                             c1.CategoryName,
                             Quantity = s.ReturnQuantity,
                             u1.UnitName,
                             s.SellingPrice,
                             s.GSTPercentage,
                             s.GrossAmount,
                             s.DiscountPercentage,
                             NetAmount = s.GrossAmount / s.ReturnQuantity

                         }).ToList();

                z.ForEach(z1 =>
                {
                    DataRow rRow = returnProductDataTable.NewRow();
                    rRow["ProductName"] = z1.ProductName;
                    rRow["StockCode"] = z1.StockCode;
                    rRow["DesignNo"] = z1.DesignNo;
                    rRow["CategoryName"] = z1.CategoryName;
                    rRow["Quantity"] = z1.Quantity;
                    rRow["UnitName"] = z1.UnitName;
                    rRow["SellingPrice"] = z1.SellingPrice.ToString("#,0.00");
                    rRow["GSTPercentage"] = z1.GSTPercentage.ToString("#,0.00");
                    rRow["GrossAmount"] = z1.GrossAmount.ToString("#,0.00");
                    rRow["DiscountPercentage"] = z1.DiscountPercentage.ToString("#,0.00");
                    rRow["NetAmount"] = z1.NetAmount.ToString("#,0.00");
                    returnProductDataTable.Rows.Add(rRow);
                });
                ReportDocument rp = new ReportDocument();
                rp.Load(Server.MapPath("~/Reports/newselling_invoice.rpt"));
                rp.SetDataSource(ds);
                System.IO.Stream ms = rp.ExportToStream(ExportFormatType.PortableDocFormat);
                if (rp != null)
                {
                    rp.Close();
                    rp.Dispose();
                    GC.Collect();
                }
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", ms.Length.ToString());
                Response.BinaryWrite(AppData.ReadFully(ms));
                Response.End();

            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
            }
            return View();
        }
        public ActionResult ExchangeSellInvoice1(string id)
        {
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                SqlConnection connection = new SqlConnection(dataContext.Connection.ConnectionString);
                var sell = dataContext.Sells.First(x => x.SellId == Convert.ToInt32(id));
                var returnItem = dataContext.ReturnProducts.First(x => x.NewSellId == Convert.ToInt32(id));
                var oldSells = dataContext.ReturnProducts.Where(x => x.NewSellId == sell.SellId);
                int oldSellId = oldSells.Any() ? oldSells.First().SellId : 0;
                List<string> productStockIds = dataContext.SellProducts.Where(x => x.SellId == sell.SellId).Select(x => x.ProductStockId.ToString()).ToList();
                //List<string> ReturnproductStockIds = dataContext.SellProducts.Where(x => x.SellId == returnItem.SellId).Select(x => x.ProductStockId.ToString()).ToList();
                List<string> ReturnproductStockIds = (from a in dataContext.ReturnProducts
                                                      join a1 in dataContext.SellProducts
                                                      on a.SellProductId equals a1.SellProductId

                                                      where a.SellId == returnItem.SellId
                                                      select a1.ProductStockId.ToString()
                                                      ).ToList();

                DataSet ds = new DataSet();
                DataTable EmployeeDataTable = new DataTable("Employee");
                SqlCommand cmd = new SqlCommand("select * from Employee where EmployeeId = '" + sell.EmployeeId + "'", connection);
                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(EmployeeDataTable);
                ds.Tables.Add(EmployeeDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable sellDataTable = new DataTable("Sell");
                cmd = new SqlCommand("select * from Sell where SellId = '" + id + "'", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(sellDataTable);
                ds.Tables.Add(sellDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable SellProductDataTable = new DataTable("SellProduct");
                cmd = new SqlCommand("select * from SellProduct where SellId = '" + id + "'", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(SellProductDataTable);
                ds.Tables.Add(SellProductDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable UnitDataTable = new DataTable("Unit");
                cmd = new SqlCommand("select * from Unit", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(UnitDataTable);
                ds.Tables.Add(UnitDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                //DataTable SizeDataTable = new DataTable("Size");
                //cmd = new SqlCommand("select * from Size", connection);
                //dataAdapter = new SqlDataAdapter(cmd);
                //dataAdapter.Fill(SizeDataTable);
                //ds.Tables.Add(SizeDataTable);
                //dataAdapter.Dispose();
                //cmd.Dispose();

                DataTable CategoryDataTable = new DataTable("Category");
                cmd = new SqlCommand("select * from Category", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(CategoryDataTable);
                ds.Tables.Add(CategoryDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();


                DataTable ProductStockDataTable = new DataTable("ProductStock");
                cmd = new SqlCommand("select * from ProductStock where ProductStockId in (" + string.Join(",", productStockIds) + ")", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(ProductStockDataTable);
                ds.Tables.Add(ProductStockDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable ProductDataTable = new DataTable("Product");
                cmd = new SqlCommand("select * from Product p1 join ProductStock p2 on p1.ProductId = p2.ProductId where p2.ProductStockId in (" + string.Join(",", productStockIds) + ")", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(ProductDataTable);
                ds.Tables.Add(ProductDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable ReturnDataTable = new DataTable("ReturnProduct");
                cmd = new SqlCommand("select * from ReturnProduct where NewSellId = '" + id + "'", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(ReturnDataTable);
                ds.Tables.Add(ReturnDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable OldBillDataTable = new DataTable("Command");
                cmd = new SqlCommand("select * from Sell  where SellId=" + oldSellId, connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(OldBillDataTable);
                ds.Tables.Add(OldBillDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable RetutnSellProductDataTable = new DataTable("Command_1");
                cmd = new SqlCommand("select * from SellProduct s1 join ReturnProduct s2 on s1.SellProductId = s2.SellProductId where s2.NewSellId = '" + id + "'", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(RetutnSellProductDataTable);
                ds.Tables.Add(RetutnSellProductDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable ReturnUnitDataTable = new DataTable("Command_2");
                cmd = new SqlCommand("select * from Unit", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(ReturnUnitDataTable);
                ds.Tables.Add(ReturnUnitDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable ReturnCategoryDataTable = new DataTable("Command_3");
                cmd = new SqlCommand("select * from Category", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(ReturnCategoryDataTable);
                ds.Tables.Add(ReturnCategoryDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();


                DataTable ReturnProductStockDataTable = new DataTable("Command_4");
                cmd = new SqlCommand("select * from ProductStock where ProductStockId in (" + string.Join(",", ReturnproductStockIds) + ")", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(ReturnProductStockDataTable);
                ds.Tables.Add(ReturnProductStockDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable ReturnProductDataTable = new DataTable("Command_5");
                cmd = new SqlCommand("select * from Product p1 join ProductStock p2 on p1.ProductId = p2.ProductId where p2.ProductStockId in (" + string.Join(",", ReturnproductStockIds) + ")", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(ReturnProductDataTable);
                ds.Tables.Add(ReturnProductDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                ReportDocument rp = new ReportDocument();
                rp.Load(Server.MapPath("~/Reports/newselling_invoice.rpt"));
                rp.SetDataSource(ds);
                System.IO.Stream ms = rp.ExportToStream(ExportFormatType.PortableDocFormat);
                if (rp != null)
                {
                    rp.Close();
                    rp.Dispose();
                    GC.Collect();
                }
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", ms.Length.ToString());
                Response.BinaryWrite(AppData.ReadFully(ms));
                Response.End();

            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
            }
            return View();
        }

        public ActionResult SellInvoice(string id)
        {
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                SellDataSet ds = new SellDataSet();
                DataTable shopDataTable = ds.Shop;
                DataTable sellDataTable = ds.Sell;
                DataTable returnProductDataTable = ds.ReturnProductDataset;
                DataTable sellProductDataTable = ds.SellProductDataset;

                var employeeId = dataContext.Sells.First(s => s.SellId == Convert.ToInt32(id)).CreatedBy;
                var shopId = dataContext.Employees.First(e => e.EmployeeId == employeeId).ShopId;

                var shop = (from s in dataContext.Shops
                            where s.ShopId == shopId
                            select new
                            {
                                s.ShopName,
                                s.Address,
                                s.ContactNo,
                                s.GstIN
                            }).First();

                DataRow shRow = shopDataTable.NewRow();
                shRow["ShopName"] = shop.ShopName;
                shRow["Address"] = shop.Address;
                shRow["ContactNo"] = shop.ContactNo;
                shRow["GstIN"] = shop.GstIN;
                shopDataTable.Rows.Add(shRow);

                var y = (from s in dataContext.Sells
                         join i in dataContext.SellProducts on s.SellId equals i.SellId
                         join p1 in dataContext.ProductStocks on i.ProductStockId equals p1.ProductStockId
                         join s2 in dataContext.Shops on p1.ShopId equals s2.ShopId
                         join d1 in dataContext.Products on p1.ProductId equals d1.ProductId
                         join c1 in dataContext.Categories on d1.CategoryId equals c1.CategoryId
                         join s1 in dataContext.Sizes on p1.SizeId equals s1.SizeId
                         join u1 in dataContext.Units on d1.UnitId equals u1.UnitId

                         where s.SellId == Convert.ToInt32(id)
                         select new
                         {
                             s.SellId,
                             i.SellProductId,
                             d1.ProductName,
                             p1.StockCode,
                             d1.DesignNo,
                             c1.CategoryName,
                             i.Quantity,
                             u1.UnitName,
                             i.SellingPrice,
                             i.GSTPercentage,
                             i.GrossAmount,
                             i.DiscountPercentage,
                             NetAmount = i.GrossAmount / i.Quantity
                         }).ToList();
                decimal TotalSellQuantity = 0;
                y.ForEach(y1 =>
                {
                    DataRow sRow = sellProductDataTable.NewRow();
                    sRow["ProductName"] = y1.ProductName;
                    sRow["StockCode"] = y1.StockCode;
                    sRow["DesignNo"] = y1.DesignNo;
                    sRow["CategoryName"] = y1.CategoryName;
                    sRow["Quantity"] = y1.Quantity;
                    sRow["UnitName"] = y1.UnitName;
                    sRow["SellingPrice"] = y1.SellingPrice.ToString("#,0.00");
                    sRow["GSTPercentage"] = y1.GSTPercentage.ToString("#,0.00");
                    sRow["GrossAmount"] = y1.GrossAmount.ToString("#,0.00");
                    sRow["DiscountPercentage"] = y1.DiscountPercentage.ToString("#,0.00");
                    sRow["NetAmount"] = y1.NetAmount.ToString("#,0.00");
                    sellProductDataTable.Rows.Add(sRow);
                    if (y1.Quantity - Math.Floor(y1.Quantity) > 0)
                        TotalSellQuantity += 1;
                    else
                        TotalSellQuantity += y1.Quantity;

                });

                var x = (from s in dataContext.Sells
                             //join i1 in dataContext.SellProducts on s.SellId equals i1.SellId

                         where s.SellId == Convert.ToInt32(id)
                         select new
                         {
                             s.SellId,
                             s.InvoiceNo,
                             s.InvoiceDate,
                             s.CustomerName,
                             s.MobileNo,
                             s.NetAmount,
                             s.DiscountAmount,
                             s.CGSTAmount,
                             s.SGSTAmount,
                             s.IGSTAmount,
                             s.GrandTotal,
                             s.RoundOff
                         }).First();




                DataRow bRow = sellDataTable.NewRow();
                bRow["InvoiceNo"] = x.InvoiceNo;
                bRow["InvoiceDate"] = x.InvoiceDate;
                bRow["CustomerName"] = x.CustomerName;
                bRow["MobileNo"] = x.MobileNo;
                bRow["SellQuantity"] = TotalSellQuantity.ToString("#,0");
                bRow["CGSTAmount"] = x.CGSTAmount.ToString("#,0.00");
                bRow["SGSTAmount"] = x.SGSTAmount.ToString("#,0.00");
                bRow["IGSTAmount"] = x.IGSTAmount.ToString("#,0.00");
                bRow["DiscountAmount"] = x.DiscountAmount.ToString("#,0.00");
                bRow["SellAmount"] = x.NetAmount.ToString("#,0.00");
                //bRow["ReturnAmount"] = ReturnAmt.ToString("#,0.00");
                bRow["NetAmount"] = x.GrandTotal.ToString("#,0.00");
                bRow["RoundOff"] = "0.00";
                //bRow["RoundOff"] = x.RoundOff.ToString("#,0.00");

                sellDataTable.Rows.Add(bRow);

                ReportDocument rp = new ReportDocument();
                rp.Load(Server.MapPath("~/Reports/selling_invoice.rpt"));
                rp.SetDataSource(ds);
                System.IO.Stream ms = rp.ExportToStream(ExportFormatType.PortableDocFormat);
                if (rp != null)
                {
                    rp.Close();
                    rp.Dispose();
                    GC.Collect();
                }
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", ms.Length.ToString());
                Response.BinaryWrite(AppData.ReadFully(ms));
                Response.End();

            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
            }
            return View();
        }
        public ActionResult SellInvoice1(string id)
        {
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                SqlConnection connection = new SqlConnection(dataContext.Connection.ConnectionString);
                var sell = dataContext.Sells.First(x => x.SellId == Convert.ToInt32(id));
                List<string> productStockIds = dataContext.SellProducts.Where(x => x.SellId == sell.SellId).Select(x => x.ProductStockId.ToString()).ToList();

                DataSet ds = new DataSet();
                DataTable EmployeeDataTable = new DataTable("Employee");
                SqlCommand cmd = new SqlCommand("select * from Employee where EmployeeId = '" + sell.EmployeeId + "'", connection);
                SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(EmployeeDataTable);
                ds.Tables.Add(EmployeeDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable sellDataTable = new DataTable("Sell");
                cmd = new SqlCommand("select * from Sell where SellId = '" + id + "'", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(sellDataTable);
                ds.Tables.Add(sellDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable SellProductDataTable = new DataTable("SellProduct");
                cmd = new SqlCommand("select * from SellProduct where SellId = '" + id + "'", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(SellProductDataTable);
                ds.Tables.Add(SellProductDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable UnitDataTable = new DataTable("Unit");
                cmd = new SqlCommand("select * from Unit", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(UnitDataTable);
                ds.Tables.Add(UnitDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable SizeDataTable = new DataTable("Size");
                cmd = new SqlCommand("select * from Size", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(SizeDataTable);
                ds.Tables.Add(SizeDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable CategoryDataTable = new DataTable("Category");
                cmd = new SqlCommand("select * from Category", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(CategoryDataTable);
                ds.Tables.Add(CategoryDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();


                DataTable ProductStockDataTable = new DataTable("ProductStock");
                cmd = new SqlCommand("select * from ProductStock where ProductStockId in (" + string.Join(",", productStockIds) + ")", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(ProductStockDataTable);
                ds.Tables.Add(ProductStockDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                DataTable ProductDataTable = new DataTable("Product");
                cmd = new SqlCommand("select * from Product p1 join ProductStock p2 on p1.ProductId = p2.ProductId where p2.ProductStockId in (" + string.Join(",", productStockIds) + ")", connection);
                dataAdapter = new SqlDataAdapter(cmd);
                dataAdapter.Fill(ProductDataTable);
                ds.Tables.Add(ProductDataTable);
                dataAdapter.Dispose();
                cmd.Dispose();

                ReportDocument rp = new ReportDocument();
                rp.Load(Server.MapPath("~/Reports/selling_invoice.rpt"));
                rp.SetDataSource(ds);
                System.IO.Stream ms = rp.ExportToStream(ExportFormatType.PortableDocFormat);
                if (rp != null)
                {
                    rp.Close();
                    rp.Dispose();
                    GC.Collect();
                }
                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", ms.Length.ToString());
                Response.BinaryWrite(AppData.ReadFully(ms));
                Response.End();

            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
            }
            return View();
        }
    }
}