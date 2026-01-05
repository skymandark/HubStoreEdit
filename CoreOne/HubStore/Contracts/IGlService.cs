using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;

namespace CoreOne.HubStore.Contracts
{
    public interface IGlService : IBaseService<Branch>
    {
        void ComposeAccountIdForBranch(int branchId, List<SectionTypeGlDto> sectionType, List<PaymentTypeGlDto> paymentType, string userName, string ipAddress, string branchNameArabic, string branchNameEnglish, bool isEdit);

        void BranchAccountOperation(string userName, string ipAddress, int branchId, string branchNameArabic, string branchNameEnglish, List<ComposeGlAccountId> accountList, List<SectionTypeGlDto> sectionType, bool isEdit);

        void SupplierAccountOperation(string userName, string ipAddress, int supplierId, string supplierNameArabic, string supplierNameEnglish, bool isEdit);
        void ClientAccountOperation(string userName, string ipAddress, int clientId, string clientNameArabic, string clientNameEnglish, bool isEdit);

        List<GlSysAccount> GetGlSysAccount();

    }
}
