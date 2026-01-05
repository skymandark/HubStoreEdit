using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace CoreOne.HubStore.Contracts
{
    public interface IClientInvoiceDetailService : IBaseService<ClientInvoiceDetail>
    {
        List<SoDetailInvoice> GetSoDetailForInvoice(int sellOrderId, string useId);
        List<SoDetailInvoice> GetSoDetailForEditInvoice(int sellOrderId, int requestId, string useId);
        List<ClientInvoiceDetailVm> GetRequestDetails(int id, string userId, int sellOrderId);
        bool IsClientInvoiceCompleted(int sellOrderId);
        List<ClientInvoiceDetailVm> GetStockOutDetail(int stockOutHeaderId, string userId, int sellOrderId);
        List<ClientInvoiceDetailVm> GetAllStockOutDetail(string userId, int sellOrderId);

        ClientInvoicesReportVm GetClientInvoiceReport(int invoiceId);

        // الاصناف الراكدة
        IQueryable<StagnantItemsReportVm> GetStagnantItems(DateTime FromDate,DateTime ToDate);

        /// <summary>
        /// استبعاد الإصناف
        /// </summary>
        /// <returns></returns>
        IQueryable<ExcludeClientInvoicesVm> GetAllItemsSalesExclude(); //جميع الأصناف المستبعدة من فواتير العملاء
        IQueryable<ExcludeClientInvoicesVm> GetItemsToSalesExclude(DateTime fromDate, DateTime toDate, int itemId); //الأصناف التي سوف يتم تحديد استبعادها من عدمه
        SuccessMessageDto UpdateSalesToBeExcluded(List<ExcludeClientInvoicesVm> salesVm); //تحديث الأصناف المستبعدة



        //Sales Reports Write Here ....
        /// <summary>
        ///  متوسط مبيعات عن فترة
        /// </summary>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        IQueryable<AverageSalesVm> GetAverageSalesWithinPeriod(DateTime fromDate, DateTime toDate);  //متوسط المبيعات عن فترة

        /// <summary>
        /// تقرير المبيعات تكلفة وارباح ومبالغ مقسم اصناف واجمالي عام مع مع اضافة pie chart
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        IQueryable<SalesPositionVm> GetSalesPosition(SalesPositionVm position);
        public IQueryable<SalesPositionVm> GetAllMainItemsPosition(SalesPositionVm position);
        public IQueryable<SalesPositionVm> GetAllSubItemsPosition(SalesPositionVm position);
        public IQueryable<SalesPositionVm> GetAllSectionsPosition(SalesPositionVm position);
        public IQueryable<SalesPositionVm> GetAllItemsPosition(SalesPositionVm position);
        public IQueryable<SalesPositionVm> GetSalesClientsPosition(SalesPositionVm position);

        IQueryable<ClientDealingsDto> GetClientDealings(DateTime fromDate, DateTime toDate, int? clientId,
            int? clientSubCategoryId, int reportType, DateTime? fromDate2, DateTime? toDate2);

        IQueryable<ProductivityDto> GetProductivity(DateTime fromDate, DateTime toDate, int? clientCategoryId, int reportType, int? clientSubCategoryId, int? districtId);


        /// <summary>
        /// تقرير الربحية
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        IQueryable<ProfitabilityReportDto>GetProfitabilityData(DateTime fromDate,DateTime toDate);

    }
}
