using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Dynamic;
using ShivTextile.Models;
using Shiv;

namespace ShivTextile.Controllers.api
{
    [RoutePrefix("api/supplierPayment")]
    public class SupplierPaymentController : ApiController
    {

        [HttpPost]
        [Route("SupplierList")]
        public ExpandoObject SupplierList(Supplier model)
        {
            dynamic ResponseMessage = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dataContext = new ShimlaDressDataContext();
                var list = from d1 in dataContext.Suppliers

                           orderby d1.SupplierId descending
                           select new
                           {
                               d1.SupplierId,
                               d1.CompanyName,
                               d1.ContactPersonName,
                               d1.GSTNo,
                               d1.StateCode,
                               d1.MobileNo,
                               d1.Email,
                               d1.FullAddress,
                               d1.Status,
                               StatusName = Enum.GetName(typeof(Status), d1.Status),
                               d1.UpdatedDate,
                           };

                ResponseMessage.SupplierList = list.ToList();
                ResponseMessage.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                ResponseMessage.Message = ex.Message;
            }
            return ResponseMessage;
        }

        [HttpPost]
        [Route("PartyPaymentList")]
        public ExpandoObject PartyPaymentList()
        {
            dynamic response = new ExpandoObject();
            ShimlaDressDataContext dc = new ShimlaDressDataContext();
            try
            {
                //var list = (from p in dc.Purchases
                //            join s in dc.SupplierPayments
                //            on p.SupplierId equals s.SupplierId
                //            join s1 in dc.Suppliers
                //            on s.SupplierId equals s1.SupplierId
                //            group new { p, s, s1 } by new { s1.SupplierId }
                //            into grp
                //            //orderby grp.Select(x => x.s.PaymentDate) descending

                //            select new
                //            {
                //                Count = grp.Count(),
                //                grp.Key.SupplierId,
                //                //grp.Select(x=>x.CompanyName),
                //                CompanyName = grp.Select(x => x.s1.CompanyName).Distinct(),
                //                TotalPurchase = grp.Sum(x => x.p.GrandTotal),

                //                TotalPaid = grp.Sum(x => x.s.TotalAmount),
                //                TotalDue = grp.Sum(x => x.p.GrandTotal) - grp.Sum(x => x.s.TotalAmount)
                //            }).ToList();

                var list = (from s in dc.Suppliers
                            join p1 in dc.Purchases on s.SupplierId equals p1.SupplierId into subPurchases
                            join p2 in dc.SupplierPayments on s.SupplierId equals p2.SupplierId into subSupplierPayments
                            select new
                            {
                                CompanyName = s.CompanyName,
                                TotalPurchase = subPurchases.Any() ? subPurchases.Sum(x => x.GrandTotal) : 0,

                                TotalPaid = subSupplierPayments.Any() ? subSupplierPayments.Sum(s => s.TotalAmount) : 0,
                                // TotalDue = grp.Sum(x => x.p.GrandTotal) - grp.Sum(x => x.s.TotalAmount)
                            }).ToList();

                response.PartyPaymentList = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        public partial class PartyPaymentDetailsModel
        {
            public string InvoiceNo { get; set; }
            public DateTime? InvoiceDate { get; set; }
            public DateTime? PaymentDate { get; set; }
            public Decimal TotalAmount { get; set; }
            public Decimal PaidAmount { get; set; }
            public Decimal DuesAmount { get; set; }
            public string TransactionNo { get; set; }
            public string Remarks { get; set; }
            //public string PaymentModeName { get { return Enum.GetName(typeof(PaymentMode), PaymentMode); } }
            //public string PaymentStatusName { get { return Enum.GetName(typeof(PaymentStatus), PaymentStatus); } }
            public string Particular { get; set; }
            public string PaymentMode { get; set; }
            public string PaymentStatus { get; set; }
            public DateTime Date { get; set; }
        }

        [HttpPost]
        [Route("SupplierPaymentHistory")]
        public ExpandoObject SupplierPaymentHistory(Supplier model)
        {
            dynamic response = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dc = new ShimlaDressDataContext();

                var SupplierPayment = (from s in dc.SupplierPayments
                                       join s1 in dc.Suppliers
                                       on s.SupplierId equals s1.SupplierId
                                       where (model.SupplierId == s.SupplierId || model.SupplierId == 0)

                                       orderby s.PaymentDate descending
                                       select new PartyPaymentDetailsModel
                                       {
                                           //s.SupplierPaymentId,
                                           //s1.CompanyName,
                                           PaymentDate = s.PaymentDate,
                                           PaidAmount = s.TotalAmount,
                                           TotalAmount = 0,
                                           //s.PaymentMode,
                                           PaymentMode = Enum.GetName(typeof(PaymentMode), s.PaymentMode),
                                           TransactionNo = s.TransactionDetail,
                                           Remarks = s.Remarks,
                                           Particular = "Payment",
                                           //s.Status,
                                           PaymentStatus = Enum.GetName(typeof(PaymentStatus), s.Status)
                                       }).ToList();

                var SuplierPurchase = (from p in dc.Purchases
                                           //join pi in dc.PurchaseProducts
                                           //on p.PurchaseId equals pi.PurchaseId
                                           //join p2 in dc.Products
                                           //on pi.ProductId equals p2.ProductId
                                       where (model.SupplierId == p.SupplierId || model.SupplierId == 0)
                                       select new PartyPaymentDetailsModel
                                       {
                                           //p.SupplierId,
                                           //p.PurchaseId,
                                           //p.PartyType,
                                           InvoiceDate = p.InvoiceDate,
                                           InvoiceNo = p.InvoiceNo,
                                           //pi.DiscountAmount,
                                           //p.TotalProductAmount,
                                           //pi.MRP,
                                           //p.TotalCharges,
                                           //pi.SellingPrice,
                                           //pi.TaxableAmount,
                                           //pi.CGSTAmount,
                                           //pi.SGSTAmount,
                                           //pi.IGSTAmount,
                                           //p.NetAmount,
                                           //pi.CostPrice,
                                           //p.RoundOff,
                                           //pi.Quantity,
                                           PaidAmount = 0,
                                           TotalAmount = p.GrandTotal,
                                           //pi.BasicAmount,
                                           //pi.DiscountPercentage,
                                           //pi.GSTPercentage,
                                           //pi.GrossAmount,
                                           //p.PurchaseStatus,
                                           Particular = "Purchase"
                                       }).ToList();
                SupplierPayment.AddRange(SuplierPurchase);
                response.SupplierPaymentHistory = SupplierPayment.OrderByDescending(x => x.InvoiceDate);
                response.Message = ConstantData.SuccessMessage;

            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        // GR (Goods Return) history for a supplier: every return transaction
        // (GrSupplier header row) raised against that supplier, so the
        // Supplier Payment Detail page can show how much stock/amount has
        // been returned to them alongside how much has been paid.
        [HttpPost]
        [Route("SupplierGRHistory")]
        public ExpandoObject SupplierGRHistory(Supplier model)
        {
            dynamic response = new ExpandoObject();
            try
            {
                ShimlaDressDataContext dc = new ShimlaDressDataContext();

                var list = (from g in dc.GrSuppliers
                            where (model.SupplierId == g.SupplierId || model.SupplierId == 0)
                            orderby g.GrDate descending
                            select new
                            {
                                g.GrSupplierId,
                                g.SupplierId,
                                g.GrCode,
                                g.GrDate,
                                g.TotalQuantity,
                                g.TotalTaxableAmount,
                                g.TotalGSTAmount,
                                g.TotalAmount
                            }).ToList();

                response.SupplierGRHistory = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("SupplierPaymentList")]
        public ExpandoObject SupplierPaymentList(SupplierPayment model)
        {
            dynamic response = new ExpandoObject();
            ShimlaDressDataContext dc = new ShimlaDressDataContext();
            try
            {
                var list = (from s in dc.SupplierPayments
                            join s1 in dc.Suppliers
                            on s.SupplierId equals s1.SupplierId
                            where (model.SupplierId == s.SupplierId || model.SupplierId == 0)

                            orderby s1.CompanyName ascending, s.PaymentDate descending
                            select new
                            {
                                s.SupplierPaymentId,
                                s1.SupplierId,
                                s1.CompanyName,
                                s1.ContactPersonName,
                                s1.MobileNo,
                                s1.GSTNo,
                                s.PaymentDate,
                                s.TotalAmount,
                                s.PaymentMode,
                                PaymentModeName = Enum.GetName(typeof(PaymentMode), s.PaymentMode),
                                s.TransactionDetail,
                                s.Remarks,
                                s.Status,
                                StatusName = Enum.GetName(typeof(PaymentStatus), s.Status)
                            }).ToList();
                response.SupplierPaymentList = list;
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }

        [HttpPost]
        [Route("SaveSupplierPayment")]
        public ExpandoObject SaveSupplierPayment(SupplierPayment model)
        {
            dynamic response = new ExpandoObject();
            ShimlaDressDataContext dc = new ShimlaDressDataContext();
            try
            {
                SupplierPayment payment = null;
                if (model.SupplierPaymentId > 0)
                    payment = dc.SupplierPayments.Where(x => x.SupplierPaymentId == model.SupplierPaymentId).First();
                else
                    payment = new SupplierPayment();
                payment.SupplierId = model.SupplierId;
                payment.PaymentDate = model.PaymentDate;
                payment.TotalAmount = model.TotalAmount;
                payment.PaymentMode = model.PaymentMode;
                payment.TransactionDetail = model.TransactionDetail;
                payment.Remarks = model.Remarks;
                payment.Status = model.Status;
                if (payment.SupplierPaymentId == 0)
                    dc.SupplierPayments.InsertOnSubmit(payment);
                dc.SubmitChanges();
                response.Message = ConstantData.SuccessMessage;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }
            return response;
        }
    }
}