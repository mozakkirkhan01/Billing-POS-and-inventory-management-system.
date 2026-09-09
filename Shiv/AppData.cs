using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shiv
{
    public class AppData
    {
        public static string RestoreSpecialCharacter(String value)
        {
            value = value.Replace("sadsahgd5", "+");
            value = value.Replace("dssjkhhjskald5", "/");
            value = value.Replace("43232423", "&");
            return value;
        }
        public static byte[] ReadFully(Stream input)
        {
            byte[] buffer = new byte[16 * 1024];
            using (MemoryStream ms = new MemoryStream())
            {
                int read;
                while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, read);
                }
                return ms.ToArray();
            }
        }
        //public static string GenerateStockCode(ShimlaDressDataContext dataContext,int ShopId)
        //{
        //    int SlNo = 0;
        //    var Productdata = dataContext.ProductStocks.Where(x => x.ShopId == ShopId);
        //    var data = Productdata.OrderByDescending(x=>x.ProductStockId);
        //    if (data.Any())
        //        SlNo = Convert.ToInt32(data.First().StockCode.Substring(3));
        //    SlNo += 1;
        //    return "PS" + SlNo.ToString("D9");
        //}

        public static string GenerateStockCode(ShimlaDressDataContext dataContext, int ShopId)
        {
            int SlNo = 0;
            IQueryable<ProductStock> Productdata;

            // Check if ShopId is 1 or 3, then fetch the same stock code.
            if (ShopId == 1 || ShopId == 3)
            {
                Productdata = dataContext.ProductStocks.Where(x => x.ShopId == 1 || x.ShopId == 3);
            }
            else
            {
                Productdata = dataContext.ProductStocks.Where(x => x.ShopId == ShopId);
            }

            // Order by ProductStockId descending to get the last stock code.
            var data = Productdata.OrderByDescending(x => x.ProductStockId);

            if (data.Any())
            {
                // Extract the last StockCode and get the numeric part.
                SlNo = Convert.ToInt32(data.First().StockCode.Substring(2));
            }

            // Increment the StockCode
            SlNo += 1;

            // Generate StockCode in the format PS000000001
            return "PS" + SlNo.ToString("D9");
        }


        public static string GenerateSVStockCode(ShimlaDressDataContext dataContext,int ShopId)
        {
            int SlNo = 0;
            var Productdata = dataContext.ProductStocks.Where(x => x.ShopId == ShopId);
            var data = Productdata.OrderByDescending(x => x.ProductStockId);
            //var data = dataContext.ProductStocks.OrderByDescending(x => x.ProductStockId);
            if (data.Any())
                SlNo = Convert.ToInt32(data.First().StockCode.Substring(3));
            SlNo += 1;
            return "PV" + SlNo.ToString("D9");
        }

        public static string GenerateGRCode(ShimlaDressDataContext dataContext)
        {
            int SlNo = 0;
            var data = dataContext.GrSuppliers.OrderByDescending(x => x.GrSupplierId);
            if (data.Any())
                SlNo = Convert.ToInt32(data.First().GrCode.Substring(3));
            SlNo += 1;
            return "GR" + SlNo.ToString("D9");
        }

        public static string GenerateInvoiceCode(ShimlaDressDataContext dataContext)
        {
            int SlNo = 0;
            var data = dataContext.Sells.OrderByDescending(x => x.SellId);
            if (data.Any())
                SlNo = Convert.ToInt32(data.First().InvoiceNo);
            SlNo += 1;
            return SlNo.ToString();
        }
        public static string GenerateInvoiceCode2(ShimlaDressDataContext dataContext)
        {
            int SlNo = 0;
            var data = dataContext.DirectSells.OrderByDescending(x => x.DirectSellId);
            if (data.Any())
                SlNo = Convert.ToInt32(data.First().InvoiceNo);
            SlNo += 1;
            return SlNo.ToString();
        }
        public static string GenerateEmployeeCode(ShimlaDressDataContext dataContext)
        {
            int SlNo = 0;
            var data = dataContext.Employees.OrderByDescending(x => x.EmployeeId);
            if (data.Any())
                SlNo = Convert.ToInt32(data.First().EmployeeCode.Substring(3));
            SlNo += 1;
            return "EP" + SlNo.ToString("D6");
        }

        public static string GenerateSTSVCode(ShimlaDressDataContext dataContext)
        {
            int SlNo = 0;
            var data = dataContext.TransferToSVs.OrderByDescending(x => x.TransferId);
            if (data.Any())
                SlNo = Convert.ToInt32(data.First().TransferCode.Substring(5));
            SlNo += 1;
            return "STSV" + SlNo.ToString("D6");
        }
    }
}
