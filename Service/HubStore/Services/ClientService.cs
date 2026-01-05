using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Helpers;
using CoreOne.HubStore.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Win32.SafeHandles;
using Service.HubStore.Helpers;

namespace Service.HubStore.Services
{
    public class ClientService : BaseService<Client>, IClientService
    {
        private readonly IConfiguration _configuration;
        private readonly IGlService _glService;

        public ClientService(IRepository<Client> repository, IConfiguration configuration, IGlService glService) : base(repository)
        {
            _configuration = configuration;
            _glService = glService;
        }

        public List<ClientVm> GetAllClients()
        {
            throw new NotImplementedException();
        }

        public List<ClientVm> GetClientsForIndex()
        {
            var clients = _repository.GetAll().AsQueryable().Select(x => new ClientVm()
            {
                BaseId = x.BaseId,
                NameArab = x.NameArab,
                NameEng = x.NameEng,
                CityName = x.City.Name_Arab,
                DealerName = x.Dealer.NameArab,
                DistrictName = x.District.Name_Arab,
                AccountId = x.AccountId,
                AddressArab = x.AddressArab,
                AddressEng = x.AddressEng,
                ClientCategoryName = x.ClientCategory.NameArab,
                ContractEndDate = x.ContractEndDate,
                ContractStartDate = x.ContractStartDate,
                VatIncluded = x.VatIncluded,
                VatAccount = x.VatAccount,
                Fax = x.Fax,
                Phone = x.Phone,
                Email = x.Email,
                Notes = x.Notes,
                SalesPerson = x.SalesPerson,
                PaidPercent = x.PaidPercent,
                MaxDiscountValue = x.MaxDiscountValue,
                EmployeeId = x.EmployeeId,
                ContractTypeName = x.ContractType.NameArab,
                DiscountPercentNational = x.DiscountPercentNational,
                DiscountPercentExported = x.DiscountPercentExported,
                ClientTarget = x.ClientTarget,
                CreditLimit = x.CreditLimit,
                CreditDays = x.CreditDays,
                MaxDepositValue = x.MaxDepositValue,
                ContractDiscountTypeName = x.ContractDiscountTypeDef.NameArab,
                SuspendedName = x.ClientSuspendedDef.NameArab,
            }).ToList();
            return clients;
        }

        public SuccessMessageDto AddNewClient(ClientVm itemVm, string userName, string ipAddress)
        {
            SuccessMessageDto model = new SuccessMessageDto();

            model.Success = false;
            model.Message = null;
            if (itemVm.BaseId == 0)
            {
                // For Create
                var newClient = new Client()
                {
                    BaseId = _repository.GetMaxId(),
                    NameArab = itemVm.NameArab,
                    NameEng = itemVm.NameEng,
                    CityId = itemVm.CityId,
                    VatIncluded = itemVm.VatIncluded,
                    Notes = itemVm.Notes,
                    AccountId = itemVm.AccountId,
                    AddressArab = itemVm.AddressArab,
                    AddressEng = itemVm.AddressEng,
                    CreditDays = itemVm.CreditDays,
                    Phone = itemVm.Phone,
                    PaidPercent = itemVm.PaidPercent,
                    CreditLimit = itemVm.CreditLimit,
                    DoctorName = itemVm.DoctorName,
                    Fax = itemVm.Fax,
                    Email = itemVm.Email,
                    SalesPerson = itemVm.SalesPerson,
                    ClientCategoryId = itemVm.ClientCategoryId,
                    ContractDiscountType = itemVm.ContractDiscountType,
                    ContractEndDate = itemVm.ContractEndDate,
                    ContractStartDate = itemVm.ContractStartDate,
                    DealerId = itemVm.DealerId,
                    ContractTypeId = itemVm.ContractTypeId,
                    DistrictId = itemVm.DistrictId,
                    MaxDepositValue = itemVm.MaxDepositValue,
                    MaxDiscountValue = itemVm.MaxDiscountValue,
                    DiscountPercentNational = itemVm.DiscountPercentNational,
                    DiscountPercentExported = itemVm.DiscountPercentExported,
                    ClientTarget = itemVm.ClientTarget,
                    EmployeeId = itemVm.EmployeeId,
                    VatAccount = itemVm.VatAccount,
                    Suspended = itemVm.Suspended,
                    ActionDate = DateTime.Now,
                    LicenseDate = itemVm.LicenseDate,
                    LicenseNumber = itemVm.LicenseNumber,
                    ClientSubCategoryId = itemVm.ClientSubCategoryId,
                    UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                    Hide = false,
                    ActionType = "I",
                    TrafficLineId = itemVm.ClientCategoryId == 2 ? itemVm.TrafficLineId : null,
                    ClientNationalityId = itemVm.ClientNationalityId
                    
                };

                _repository.Insert(newClient);
                _repository.SaveChanges();

                //_glService.SupplierAccountOperation(userName, ipAddress, newClient.BaseId, newClient.NameArab, newClient.NameEng, false);
                model.Message = " تم إضافة العميل  " + itemVm.NameArab + " بنجاح ";
                model.Success = true;
            }
            else
            {
                // For Update

                var oldClient = _repository.FindBy(x => x.BaseId == itemVm.BaseId).AsNoTracking().FirstOrDefault();
                if (oldClient != null)
                {
                    oldClient.NameArab = itemVm.NameArab;
                    oldClient.NameEng = itemVm.NameEng;
                    oldClient.CityId = itemVm.CityId;
                    oldClient.VatIncluded = itemVm.VatIncluded;
                    oldClient.Notes = itemVm.Notes;
                    oldClient.AccountId = itemVm.AccountId;
                    oldClient.AddressArab = itemVm.AddressArab;
                    oldClient.AddressEng = itemVm.AddressEng;
                    oldClient.CreditDays = itemVm.CreditDays;
                    oldClient.Phone = itemVm.Phone;
                    oldClient.PaidPercent = itemVm.PaidPercent;
                    oldClient.CreditLimit = itemVm.CreditLimit;
                    oldClient.Fax = itemVm.Fax;
                    oldClient.DoctorName = itemVm.DoctorName;
                    oldClient.Email = itemVm.Email;
                    oldClient.SalesPerson = itemVm.SalesPerson;
                    oldClient.ClientCategoryId = itemVm.ClientCategoryId;
                    oldClient.ContractDiscountType = itemVm.ContractDiscountType;
                    oldClient.ContractEndDate = itemVm.ContractEndDate;
                    oldClient.ContractStartDate = itemVm.ContractStartDate;
                    oldClient.DealerId = itemVm.DealerId;
                    oldClient.ContractTypeId = itemVm.ContractTypeId;
                    oldClient.DistrictId = itemVm.DistrictId;
                    oldClient.MaxDepositValue = itemVm.MaxDepositValue;
                    oldClient.MaxDiscountValue = itemVm.MaxDiscountValue;
                    oldClient.DiscountPercentNational = itemVm.DiscountPercentNational;
                    oldClient.DiscountPercentExported = itemVm.DiscountPercentExported;
                    oldClient.ClientTarget = itemVm.ClientTarget;
                    oldClient.EmployeeId = itemVm.EmployeeId;
                    oldClient.VatAccount = itemVm.VatAccount;
                    oldClient.LicenseNumber = itemVm.LicenseNumber;
                    oldClient.LicenseDate = itemVm.LicenseDate;
                    oldClient.Suspended = itemVm.Suspended;
                    oldClient.ClientSubCategoryId = itemVm.ClientSubCategoryId;
                    oldClient.ActionDate = DateTime.Now;
                    oldClient.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                    oldClient.Hide = false;
                    oldClient.ActionType = "U";
                    oldClient.TrafficLineId = itemVm.ClientCategoryId == 2 ? itemVm.TrafficLineId : null;
                    _repository.Update(oldClient);
                    _repository.SaveChanges();
                    //_glService.SupplierAccountOperation(userName, ipAddress, oldClient.BaseId, oldClient.NameArab, oldClient.NameEng, true);
                    model.Message = " تم تعديل العميل  " + itemVm.NameArab + " بنجاح ";
                    model.Success = true;
                }
            }

            return model;
        }


        public List<AutoCompleteDecimalStringDto> GetAccountIdAutoComplete(decimal term)
        {
            var connectionString = _configuration.GetConnectionString("HubStore");
            var connectionString2 = _configuration.GetConnectionString("HubStore2");

            try
            {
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
            catch (Exception e)
            {
                Console.WriteLine(e);
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetAccountAutoComplete", connectionString2, new SqlParameter("@ACCOUNTID", term), new SqlParameter("@ACCOUNTNAMEA", DBNull.Value));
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
        }

        public List<AutoCompleteDecimalDto> GetAccountNameAutoComplete(string term)
        {
            var connectionString = _configuration.GetConnectionString("HubStore");
            var connectionString2 = _configuration.GetConnectionString("HubStore2");

            try
            {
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
            catch (Exception e)
            {
                Console.WriteLine(e);
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetAccountAutoComplete", connectionString2, new SqlParameter("@ACCOUNTID", DBNull.Value), new SqlParameter("@ACCOUNTNAMEA", term));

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
        }

        public List<AutoCompleteDecimalStringDto> GetAccountNameDropDown()
        {
            var connectionString = _configuration.GetConnectionString("HubStore");
            var connectionString2 = _configuration.GetConnectionString("HubStore2");

            try
            {
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetAccountDropDown", connectionString);
                var accountQuery = rtnTable.ToCollection<ReturnFromGetAccountAutoComplete>().ToList();
                var accountList = accountQuery.Select(x => new AutoCompleteDecimalStringDto()
                {
                    BaseId = x.ACCOUNTID,
                    NameArab = x.ACCOUNTNAMEA
                }).ToList();

                return accountList;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetAccountDropDown", connectionString2);

                var accountQuery = rtnTable.ToCollection<ReturnFromGetAccountAutoComplete>().ToList();
                var accountList = accountQuery.Select(x => new AutoCompleteDecimalStringDto()
                {
                    BaseId = x.ACCOUNTID,
                    NameArab = x.ACCOUNTNAMEA
                }).ToList();

                return accountList;
            }
        }

        public List<AutoCompleteDto> GetEmployeeIdAutoComplete(long term)
        {
            var connectionString = _configuration.GetConnectionString("HubStore");
            var connectionString2 = _configuration.GetConnectionString("HubStore2");

            try
            {
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetClientAutoComplete", connectionString, new SqlParameter("@BaseId", term), new SqlParameter("@Name", DBNull.Value));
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
            catch (Exception e)
            {
                Console.WriteLine(e);
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetClientAutoComplete", connectionString2, new SqlParameter("@BaseId", term), new SqlParameter("@Name", DBNull.Value));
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
        }

        public List<AutoCompleteDto> GetAllEmployeeIdName()
        {
            var connectionString = _configuration.GetConnectionString("HubStore");
            var connectionString2 = _configuration.GetConnectionString("HubStore2");

            try
            {
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetClientAutoComplete", connectionString, new SqlParameter("@BaseId", DBNull.Value), new SqlParameter("@Name", DBNull.Value));
                var customerQuery = rtnTable.ToCollection<ReturnFromGetCustomerAutoComplete>().ToList();
                var employees = customerQuery.Select(x => new AutoCompleteDto()
                {
                    NameArab = x.NameArab,
                    BaseId = x.BaseId
                }).ToList();
                return employees;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetClientAutoComplete", connectionString2, new SqlParameter("@BaseId", DBNull.Value), new SqlParameter("@Name", DBNull.Value));
                var customerQuery = rtnTable.ToCollection<ReturnFromGetCustomerAutoComplete>().ToList();
                var employees = customerQuery.Select(x => new AutoCompleteDto()
                {
                    NameArab = x.NameArab,
                    BaseId = x.BaseId
                }).ToList();
                return employees;
            }
        }

        public List<AutoCompleteStringDto> GetEmployeeNameAutoComplete(string term)
        {
            var connectionString = _configuration.GetConnectionString("HubStore");
            var connectionString2 = _configuration.GetConnectionString("HubStore2");

            try
            {
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetClientAutoComplete", connectionString, new SqlParameter("@BaseId", DBNull.Value), new SqlParameter("@Name", term));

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
            catch (Exception e)
            {
                Console.WriteLine(e);
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetClientAutoComplete", connectionString2, new SqlParameter("@BaseId", DBNull.Value), new SqlParameter("@Name", term));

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
        }

        public List<AutoCompleteDto> GetEmployeeNameDropDown()
        {
            var connectionString = _configuration.GetConnectionString("HubStore");
            var connectionString2 = _configuration.GetConnectionString("HubStore2");

            try
            {
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetEmployeeDropDown", connectionString);

                var customerQuery = rtnTable.ToCollection<ReturnFromGetCustomerAutoComplete>().ToList();

                var customerList = customerQuery.Select(x => new AutoCompleteDto()
                {
                    BaseId = x.BaseId,
                    NameArab = x.NameArab
                }).ToList();

                return customerList;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                var rtnTable = _repository.SqlQueryStoreProcedure("usp_GetEmployeeDropDown", connectionString2);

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
}
