using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Dtos.UserDetail;
using CoreOne.HubStore.Helpers;
using Microsoft.Extensions.Configuration;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class GlService : BaseService<Branch>, IGlService
    {
        private readonly IConfiguration _configuration;

        public GlService(IRepository<Branch> repository , IConfiguration configuration) : base(repository)
        {
            _configuration = configuration;
        }

        // SYSACCOUNTS Table From Gl
        public List<GlSysAccount> GetGlSysAccount()
        {
            var connectionString = _configuration.GetConnectionString("Gl");
            var result = SqlQuery("SELECT * FROM GL_NOUR.dbo.SYSACCOUNTS", connectionString);

            var data = result.AsEnumerable().Select(dataRow => new GlSysAccount()
            {
                SERIAL = dataRow.Field<int>("SERIAL"),
                ACCOUNTNAMEA = dataRow.Field<string>("ACCOUNTNAMEA"),
                ACCOUNTNAMEE = dataRow.Field<string>("ACCOUNTNAMEE"),
                ACCOUNTID = dataRow.Field<decimal>("ACCOUNTID"),
            }).ToList();

            return data;
        }


        public void ComposeAccountIdForBranch(int branchId, List<SectionTypeGlDto> sectionType, List<PaymentTypeGlDto> paymentType, string userName, string ipAddress, string branchNameArabic, string branchNameEnglish, bool isEdit)
        {
            var accountList = new List<ComposeGlAccountId>();

            foreach (var section in sectionType)
            {
                foreach (var payment in paymentType)
                {
                    var accountId = $"{section.Id}" + $"{branchId:D4}" + $"{payment.Id:D2}";
                    var account = new ComposeGlAccountId()
                    {
                        AccountId = accountId,
                        MainAccountId = section.Id.ToString()
                    };
                    accountList.Add(account);
                }
            }
            BranchAccountOperation(userName, ipAddress, branchId, branchNameArabic, branchNameEnglish, accountList, sectionType, isEdit);
        }

        public void BranchAccountOperation(string userName, string ipAddress, int branchId, string branchNameArabic, string branchNameEnglish, List<ComposeGlAccountId> accountList, List<SectionTypeGlDto> sectionType, bool isEdit)
        {
            var connectionString = _configuration.GetConnectionString("Gl");

            foreach (var account in accountList)
            {
                var accountIdP = new SqlParameter("@ACCOUNTID", account.AccountId);
                var accountNameA = new SqlParameter("@ACCOUNTNAMEA", branchNameArabic);
                var accountNameE = new SqlParameter("@ACCOUNTNAMEE", branchNameEnglish);
                var mainAccountIdP = new SqlParameter("@MAINACCOUNTID", account.MainAccountId);
                var mainAccount = new SqlParameter("@MAINACCOUNT", false);
                var accountNature = new SqlParameter("@ACCOUNTNATURE", 2);
                var accountTypeId = new SqlParameter("@ACCOUNTTYPEID", 1);
                var accountLevel = new SqlParameter("@ACCOUNTLEVEL", 1);
                var ledgerId = new SqlParameter("@LEDGERID", 1);
                var branchIdP = new SqlParameter("@BRANCHID", branchId);
                var foroqomla = new SqlParameter("@foroqomla", false);
                var currencyId = new SqlParameter("@currid", 1);
                var userNameP = new SqlParameter("@USERNAME", userName);
                var machineIp = new SqlParameter("@MACHINEIP", ipAddress);
                var machineName = new SqlParameter("@MACHINENAME", Environment.MachineName);
                var loginUser = new SqlParameter("@LOGINUSER", userName);
                var companyName = new SqlParameter("@COMPANYNAME", "Gl_Elnour");
                SqlParameter actionType;
                if (isEdit == false)
                {
                    actionType = new SqlParameter("@ACTIONTYPE", "Insert");
                }
                else
                {
                    actionType = new SqlParameter("@ACTIONTYPE", "Update");
                }

                _repository.SqlQueryStoreProcedure("AccountOperation", connectionString, accountIdP, accountNameA,
                    accountNameE, mainAccountIdP, mainAccount, accountNature, accountTypeId, accountLevel, ledgerId,
                    branchIdP, foroqomla, currencyId, userNameP, machineIp, machineName, loginUser, companyName, actionType);
            }

        }
        public void SupplierAccountOperation(string userName, string ipAddress, int supplierId, string supplierNameArabic,
           string supplierNameEnglish, bool isEdit)
        {
            var sysAccount = GetGlSysAccount().Where(x => x.SERIAL == 12).Select(s => s.ACCOUNTID).FirstOrDefault();

            var accountId = $"{sysAccount}" + $"{supplierId:D6}";

            var connectionString = _configuration.GetConnectionString("Gl");

            var accountIdP = new SqlParameter("@ACCOUNTID", accountId);
            var accountNameA = new SqlParameter("@ACCOUNTNAMEA", supplierNameArabic);
            var accountNameE = new SqlParameter("@ACCOUNTNAMEE", supplierNameEnglish);
            var mainAccountIdP = new SqlParameter("@MAINACCOUNTID", sysAccount);
            var mainAccount = new SqlParameter("@MAINACCOUNT", false);
            var accountNature = new SqlParameter("@ACCOUNTNATURE", 2);
            var accountTypeId = new SqlParameter("@ACCOUNTTYPEID", 1);
            var accountLevel = new SqlParameter("@ACCOUNTLEVEL", 1);
            var ledgerId = new SqlParameter("@LEDGERID", 1);
            var branchIdP = new SqlParameter("@BRANCHID", supplierId);
            var foroqomla = new SqlParameter("@foroqomla", false);
            var currencyId = new SqlParameter("@currid", 1);
            var userNameP = new SqlParameter("@USERNAME", userName);
            var machineIp = new SqlParameter("@MACHINEIP", ipAddress);
            var machineName = new SqlParameter("@MACHINENAME", Environment.MachineName);
            var loginUser = new SqlParameter("@LOGINUSER", userName);
            var companyName = new SqlParameter("@COMPANYNAME", "Gl_Elnour");
            SqlParameter actionType;
            if (isEdit == false)
            {
                actionType = new SqlParameter("@ACTIONTYPE", "Insert");
            }
            else
            {
                actionType = new SqlParameter("@ACTIONTYPE", "Update");
            }

            _repository.SqlQueryStoreProcedure("AccountOperation", connectionString, accountIdP, accountNameA,
                accountNameE, mainAccountIdP, mainAccount, accountNature, accountTypeId, accountLevel, ledgerId,
                branchIdP, foroqomla, currencyId, userNameP, machineIp, machineName, loginUser, companyName, actionType);
        }

        public void ClientAccountOperation(string userName, string ipAddress, int clientId, string clientNameArabic, string clientNameEnglish, bool isEdit)
        {
            var sysAccount = GetGlSysAccount().Where(x => x.SERIAL == 11).Select(s => s.ACCOUNTID).FirstOrDefault();
            var accountId = $"{sysAccount}" + $"{clientId:D6}";

            var connectionString = _configuration.GetConnectionString("Gl");

            var accountIdP = new SqlParameter("@ACCOUNTID", accountId);
            var accountNameA = new SqlParameter("@ACCOUNTNAMEA", clientNameArabic);
            var accountNameE = new SqlParameter("@ACCOUNTNAMEE", clientNameEnglish);
            var mainAccountIdP = new SqlParameter("@MAINACCOUNTID", sysAccount);
            var mainAccount = new SqlParameter("@MAINACCOUNT", false);
            var accountNature = new SqlParameter("@ACCOUNTNATURE", 2);
            var accountTypeId = new SqlParameter("@ACCOUNTTYPEID", 1);
            var accountLevel = new SqlParameter("@ACCOUNTLEVEL", 1);
            var ledgerId = new SqlParameter("@LEDGERID", 1);
            var branchIdP = new SqlParameter("@BRANCHID", clientId);
            var foroqomla = new SqlParameter("@foroqomla", false);
            var currencyId = new SqlParameter("@currid", 1);
            var userNameP = new SqlParameter("@USERNAME", userName);
            var machineIp = new SqlParameter("@MACHINEIP", ipAddress);
            var machineName = new SqlParameter("@MACHINENAME", Environment.MachineName);
            var loginUser = new SqlParameter("@LOGINUSER", userName);
            var companyName = new SqlParameter("@COMPANYNAME", "Gl_Elnour");
            SqlParameter actionType;
            if (isEdit == false)
            {
                actionType = new SqlParameter("@ACTIONTYPE", "Insert");
            }
            else
            {
                actionType = new SqlParameter("@ACTIONTYPE", "Update");
            }

            _repository.SqlQueryStoreProcedure("AccountOperation", connectionString, accountIdP, accountNameA,
                accountNameE, mainAccountIdP, mainAccount, accountNature, accountTypeId, accountLevel, ledgerId,
                branchIdP, foroqomla, currencyId, userNameP, machineIp, machineName, loginUser, companyName, actionType);
        }
    }
}
