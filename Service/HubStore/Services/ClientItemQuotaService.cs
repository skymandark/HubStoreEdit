using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Service.HubStore.Services
{
    public class ClientItemQuotaService : BaseService<ClientItemQuota>, IClientItemQuotaService
    {
        private readonly IItemService _itemService;
        private readonly IClientService _clientService;
        private readonly IClientCategoryService _clientCategoryService;
        private readonly IClientSubCategoryService _clientSubCategoryService;

        public ClientItemQuotaService(IRepository<ClientItemQuota> repository, IItemService itemService, IClientService clientService,IClientSubCategoryService clientSubCategoryService,IClientCategoryService clientCategoryService) : base(repository)
        {
            _clientCategoryService = clientCategoryService;
            _clientSubCategoryService = clientSubCategoryService;
            _itemService = itemService;
            _clientService = clientService;
        }

        // بتجيب كل حدود الطلب على الاصناف
        public IQueryable<ClientItemQuotaDto> GetAllQuotas()
        {
            var data = from clientQuota in _repository.GetAll().AsQueryable()
                       join item in _itemService.GetAll().AsQueryable() on clientQuota.ItemId equals item.BaseId
                       join client in _clientService.GetAll().AsQueryable() on clientQuota.ClientId equals client.BaseId
                       join clientCategory in _clientCategoryService.GetAll().AsQueryable() on client.ClientCategoryId equals clientCategory.BaseId
                       join clientSubCategory in _clientSubCategoryService.GetAll().AsQueryable() on clientCategory.BaseId equals clientSubCategory.ClientCategoryId  into res from result in res.DefaultIfEmpty()
                       select new ClientItemQuotaDto
                       {
                           BaseId = clientQuota.BaseId,
                           ClientId = clientQuota.ClientId,
                           ClientName = client.NameArab,
                           FromDate = clientQuota.FromDate,
                           ItemId = clientQuota.ItemId,
                           ItemName = item.NameArab,
                           ToDate = clientQuota.ToDate,
                           QuotaQuantity = clientQuota.QuotaQuantity,
                           Notes = clientQuota.Notes,
                           ClientCategoryName = clientCategory.NameArab,
                           ClientSubCategoryName = result !=null ? result.NameArab : "غير متوفر"
                       };

            return data;
        }

        // إضافة او تعديل حد الطلب
        public SuccessMessageDto AddClientItemQuota(string UserId, string UserName, string IpAddress, ClientItemQuotaDto clientItemQuotaDto)
        {
            var successModel = new SuccessMessageDto();
            if (clientItemQuotaDto.BaseId == 0)
            {
                var itemInDb = _repository.GetAll().AsQueryable().Where(x => x.ItemId == clientItemQuotaDto.ItemId && x.ClientId == clientItemQuotaDto.ClientId && ((x.FromDate <= clientItemQuotaDto.FromDate && x.ToDate >= clientItemQuotaDto.ToDate) || (x.FromDate == clientItemQuotaDto.FromDate || x.ToDate == clientItemQuotaDto.ToDate))).FirstOrDefault();

                if (itemInDb != null)
                {
                    successModel.Success = false;
                    successModel.Message = "نأسف يوجد حد طلب على هذا الصنف فى تلك الفترة ";
                }

                else
                {
                    var ClientsArr = Array.ConvertAll(clientItemQuotaDto.MyClients.Split(','), int.Parse);
                    foreach (var clientId in ClientsArr)
                    {
                        var model = new ClientItemQuota();
                        model.BaseId = _repository.GetMaxId();
                        model.ActionDate = DateTime.Now;
                        model.ActionType = "I";
                        model.FromDate = clientItemQuotaDto.FromDate;
                        model.ToDate = clientItemQuotaDto.ToDate;
                        model.ItemId = clientItemQuotaDto.ItemId;
                        model.ClientId = clientId;
                        model.Notes = clientItemQuotaDto.Notes;
                        model.QuotaQuantity = clientItemQuotaDto.QuotaQuantity;
                        model.UserDesc = String.Concat("User=", UserName, ";", "IPAddress=", IpAddress, ";");

                        try
                        {
                            _repository.Insert(model);
                            _repository.SaveChanges();
                            successModel.Success = true;
                            successModel.Message = " تم إضافة حد الطلب بنجاح بكود " + model.BaseId;
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e);
                            successModel.Success = false;
                            successModel.Message = "نأسف لقد حدث خطأ اثناء الإضافة";

                        }
                    }
                }
            }

            else
            {
                var itemInDb = _repository.GetAll().AsQueryable().Where(x => x.ItemId == clientItemQuotaDto.ItemId && x.ClientId == clientItemQuotaDto.ClientId && ((x.FromDate <= clientItemQuotaDto.FromDate && x.ToDate >= clientItemQuotaDto.ToDate) || (x.FromDate == clientItemQuotaDto.FromDate || x.ToDate == clientItemQuotaDto.ToDate)) && x.BaseId != clientItemQuotaDto.BaseId).FirstOrDefault();

                if (itemInDb != null)
                {
                    successModel.Success = false;
                    successModel.Message = "نأسف يوجد حد طلب على هذا الصنف فى تلك الفترة ";
                }

                else
                {
                    var clientItemQuotaInDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == clientItemQuotaDto.BaseId);
                    if (clientItemQuotaInDb != null)
                    {

                        clientItemQuotaInDb.ToDate = clientItemQuotaDto.ToDate;
                        clientItemQuotaInDb.FromDate = clientItemQuotaDto.FromDate;
                        clientItemQuotaInDb.Notes = clientItemQuotaDto.Notes;
                        clientItemQuotaInDb.QuotaQuantity = clientItemQuotaDto.QuotaQuantity;

                        try
                        {
                            _repository.Update(clientItemQuotaInDb);
                            _repository.SaveChanges();
                            successModel.Success = true;
                            successModel.Message = "تم تعديل حد الطلب بنجاح بكود " + clientItemQuotaInDb.BaseId;
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e);
                            successModel.Success = false;
                            successModel.Message = "نأسف لقد حدث خطأ اثناء التعديل";

                        }

                    }

                }
            }

            return successModel;
        }

        // حذف حد طلب 
        public SuccessMessageDto DeleteClientItemQuota(int id)
        {
            var successModel = new SuccessMessageDto();
            var clientItemQuota = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
            if (clientItemQuota != null)
            {

                try
                {
                    _repository.Delete(clientItemQuota);
                    _repository.SaveChanges();
                    successModel.Success = true;
                    successModel.Message = "تم الحذف بنجاح";
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    successModel.Success = false;
                    successModel.Message = "نأسف لقد حدث خطأ اثناء الحذف";
                }
            }

            return successModel;
        }

        public List<ItemSellOrderVm> GetQuotaQuantity(int ClientId, List<ItemSellOrderVm> sellOrderList, DateTime DocDate)
        {

            if (ClientId > 0 && DocDate > DateTime.ParseExact("0001/01/01", "yyyy/MM/dd", CultureInfo.CurrentCulture))
            {
                foreach (var sellOrderItem in sellOrderList)
                {
                    var ItemId = sellOrderItem.ItemId;
                    var QuotaQty = _repository.GetAll().AsQueryable().Where(x => x.ClientId == ClientId && x.FromDate <= DocDate && x.ToDate >= DocDate && x.ItemId == ItemId).Select(x => x.QuotaQuantity).FirstOrDefault();
                    sellOrderItem.QuotaQuantity = QuotaQty;
                }
            }
            return sellOrderList;
        }
    }
}
