using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;

namespace Service.HubStore.Services
{
    public class FormsTempService : BaseService<FormsTemp> , IFormsTempService
    {
        public FormsTempService(IRepository<FormsTemp> repository) : base(repository)
        {

        }

        public FormsTemp GetTemp(int transactionTypeId, string userId)
        {
            var formsTemp = _repository.GetAll().AsQueryable()
                .FirstOrDefault(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId);
            return formsTemp;
        }

        public void RemoveTemp(int transactionTypeId, string userId)
        {
            var formsTemp = _repository.GetAll().AsQueryable()
                .FirstOrDefault(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId);
            _repository.Delete(formsTemp);
            _repository.SaveChanges();
        }

        public int GetTempCount(int transactionTypeId, string userId)
        {
            var count = _repository.GetAll().AsQueryable()
                .Count(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId);
            return count;
        }

        public void PostTemp(int transactionTypeId, string userId, string header , string detail,int detailCount, string userName, string ipAddress)
        {
            var count = _repository.GetAll().AsQueryable()
                .Count(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId);
            if (count == 0)
            {
                var formsTemp = new FormsTemp()
                {
                    BaseId = _repository.GetMaxId(),
                    TransactionTypeId = transactionTypeId,
                    UserId = userId,
                    HeaderValue = header,
                    DetailValue = detail,
                    DetailCount = detailCount,
                    UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                    ActionDate = DateTime.Now,
                    ActionType = "I"
                };
                _repository.Insert(formsTemp);
                _repository.SaveChanges();
            }
            else
            {
                var oldTemp = _repository.GetAll().AsQueryable()
                       .FirstOrDefault(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId);
                if (detailCount > 0)
                {
                    if (oldTemp != null)
                    {
                        oldTemp.HeaderValue = header;
                        oldTemp.DetailValue = detail;
                        oldTemp.DetailCount = detailCount;
                        _repository.Update(oldTemp);
                        _repository.SaveChanges();
                    }
                }
                else {
                    _repository.Delete(oldTemp);
                    _repository.SaveChanges();
                }
            }
        }
    }
}
