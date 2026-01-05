using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Helpers;
using Microsoft.Extensions.Configuration;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class SupplierService : BaseService<Supplier>, ISupplierService
    {
        private readonly IConfiguration _configuration;

        public SupplierService(IRepository<Supplier> repository, IConfiguration configuration) : base(repository)
        {
            _configuration = configuration;
            _repository = repository;
        }


        public List<AutoCompleteDecimalStringDto> GetAccountIdAutoComplete(decimal term)
        {
            var connectionString = _configuration.GetConnectionString("HubStore");

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetAccountAutoComplete", connectionString, new SqlParameter("@ACCOUNTID", term), new SqlParameter("@ACCOUNTNAMEA", DBNull.Value));
            var accountQuery = rtnTable.ToCollection<ReturnFromGetAccountAutoComplete>().ToList();
            var accountName = accountQuery.Where(x => x.ACCOUNTID == term).Select(x => new AutoCompleteDecimalStringDto()
            {
                value = x.ACCOUNTID,
                label = x.ACCOUNTID,
                NameArab = x.ACCOUNTNAMEA,
                BaseId = x.ACCOUNTID
            }).Take(20).ToList();
            return accountName;
        }

        public List<AutoCompleteDecimalDto> GetAccountNameAutoComplete(string term)
        {
            var connectionString = _configuration.GetConnectionString("HubStore");

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetAccountAutoComplete", connectionString, new SqlParameter("@ACCOUNTID", DBNull.Value), new SqlParameter("@ACCOUNTNAMEA", term));

            var accountQuery = rtnTable.ToCollection<ReturnFromGetAccountAutoComplete>().ToList();

            var accountId = accountQuery.Where(x => x.ACCOUNTNAMEA.Contains(term)).Select(x => new AutoCompleteDecimalDto()
            {
                value = x.ACCOUNTNAMEA,
                label = x.ACCOUNTNAMEA,
                NameArab = x.ACCOUNTNAMEA,
                BaseId = x.ACCOUNTID
            }).Take(20).ToList();
            return accountId;
        }

        public List<AutoCompleteDecimalStringDto> GetAccountNameDropDown()
        {
            var connectionString = _configuration.GetConnectionString("HubStore");

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetAccountDropDown", connectionString);

            var accountQuery = rtnTable.ToCollection<ReturnFromGetAccountAutoComplete>().ToList();
            var accountList = accountQuery.Select(x => new AutoCompleteDecimalStringDto()
            {
                BaseId = x.ACCOUNTID,
                NameArab = x.ACCOUNTNAMEA
            }).ToList();

            return accountList;
        }

        public List<AutoCompleteDto> GetEmployeeIdAutoComplete(long term)
        {
            var connectionString = _configuration.GetConnectionString("HubStore");

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetClientAutoComplete", connectionString, new SqlParameter("@BaseId", term), new SqlParameter("@Name", " "));
            var customerQuery = rtnTable.ToCollection<ReturnFromGetCustomerAutoComplete>().ToList();
            var customerName = customerQuery.Where(x => x.BaseId == term).Select(x => new AutoCompleteDto()
            {
                value = x.BaseId,
                label = x.BaseId,
                NameArab = x.NameArab,
                BaseId = x.BaseId
            }).Take(20).ToList();
            return customerName;
        }

        public List<AutoCompleteStringDto> GetEmployeeNameAutoComplete(string term)
       {
            var connectionString = _configuration.GetConnectionString("HubStore");

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetClientAutoComplete", connectionString, new SqlParameter("@BaseId",""), new SqlParameter("@Name", term));

            var customerQuery = rtnTable.ToCollection<ReturnFromGetCustomerAutoComplete>().ToList();
            var customerId = customerQuery.Where(x => x.NameArab.Contains(term)).Select(x => new AutoCompleteStringDto()
            {
                value = x.NameArab,
                label = x.NameArab,
                NameArab = x.NameArab,
                BaseId = x.BaseId
            }).Take(20).ToList();
            return customerId;
        }

        public List<AutoCompleteDto> GetEmployeeNameDropDown()
        {
            var connectionString = _configuration.GetConnectionString("HubStore");

            var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetEmployeeDropDown", connectionString);

            var customerQuery = rtnTable.ToCollection<ReturnFromGetCustomerAutoComplete>().ToList();

            var customerList = customerQuery.Select(x => new AutoCompleteDto()
            {
                BaseId = x.BaseId,
                NameArab = x.NameArab
            }).ToList();

            return customerList;
        }

    }
}
