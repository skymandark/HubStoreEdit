using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.ViewModels;

namespace Service.HubStore.Services
{
    public class DataTempService : BaseService<DataTemp>, IDataTempService
    {
        public DataTempService(IRepository<DataTemp> repository) : base(repository)
        {

        }

        public DataTempVm GetTemp(int transactionTypeId, string userId)
        {
            var header = _repository.GetAll()
                .AsQueryable().Where(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId && x.IsHeader == true).Select(s => s.TempContent).FirstOrDefault();
            var detail = _repository.GetAll()
                .AsQueryable().Where(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId && x.IsHeader == false)
                .Select(x => new DataTempDto
                {
                    TempOrder = x.TempOrder,
                    TempContent = x.TempContent
                }).ToList();
            
            var temp = new DataTempVm
            {
                DetailList = detail,
                Header = header
            };



            return temp;
        }

        public void ClearTempData(int transactionTypeId, string userId)
        {
            var temp = _repository.GetAll().AsQueryable()
                .Where(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId).ToList();
            _repository.DeleteRange(temp);
            _repository.SaveChanges();
        }

        public void DeleteTemp(int transactionTypeId, string userId, int tempOrder)
        {
            var temp = _repository.GetAll().AsQueryable()
                .FirstOrDefault(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId && x.TempOrder == tempOrder);
            _repository.Delete(temp);
            _repository.SaveChanges();
        }

        public int GetTempCount(int transactionTypeId, string userId)
        {
            var count = _repository.GetAll().AsQueryable()
                .Count(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId);
            return count;
        }

        public void PostTemp(int transactionTypeId, string userId, string header, string detail, int tempOrder, bool isUpdate, string userName, string ipAddress)
        {
            if (isUpdate)   //Update Temp Content
            {
                var tempDetailDb = _repository.GetAll()
                    .AsQueryable().FirstOrDefault(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId && x.TempOrder == tempOrder && x.IsHeader == false);
                if (tempDetailDb != null)
                {
                    var oldHeader = _repository.GetAll()
                        .AsQueryable().FirstOrDefault(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId && x.IsHeader);
                    if (oldHeader != null)
                    {
                        oldHeader.TempContent = header;
                        _repository.Update(oldHeader);
                        _repository.SaveChanges();
                    }

                    tempDetailDb.TempContent = detail;
                    tempDetailDb.TempOrder = tempOrder;
                    _repository.Update(tempDetailDb);
                    _repository.SaveChanges();
                }
            }
            else // Create
            {
                var count = _repository.GetAll().AsQueryable()
                    .Count(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId);
                if (count == 0) // For The First Time
                {
                    var tempHeader = new DataTemp()
                    {
                        BaseId = _repository.GetMaxId(),
                        TransactionTypeId = transactionTypeId,
                        UserId = userId,
                        TempOrder = 0,
                        TempContent = header,
                        IsHeader = true,
                        Hide = false,
                        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                        ActionDate = DateTime.Now,
                        ActionType = "I",
                        
                    };
                    _repository.Insert(tempHeader);
                    _repository.SaveChanges();

                    var tempDetail = new DataTemp()
                    {
                        BaseId = _repository.GetMaxId(),
                        TransactionTypeId = transactionTypeId,
                        UserId = userId,
                        TempOrder = tempOrder,
                        TempContent = detail,
                        IsHeader = false,
                        Hide = false,
                        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                        ActionDate = DateTime.Now,
                        ActionType = "I",
                        
                    };
                    _repository.Insert(tempDetail);
                    _repository.SaveChanges();
                }
                else // Update Header And Insert Detail
                {
                    var oldHeader = _repository.GetAll()
                        .AsQueryable().FirstOrDefault(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId && x.IsHeader == true);
                    if (oldHeader != null)
                    {
                        oldHeader.TempContent = header;
                        _repository.Update(oldHeader);
                        _repository.SaveChanges();
                    }

                    var tempDetail = new DataTemp()
                    {
                        BaseId = _repository.GetMaxId(),
                        TransactionTypeId = transactionTypeId,
                        UserId = userId,
                        TempOrder = tempOrder,
                        TempContent = detail,
                        IsHeader = false,
                        Hide = false,
                        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";"),
                        ActionDate = DateTime.Now,
                        ActionType = "I",
                    };
                    _repository.Insert(tempDetail);
                    _repository.SaveChanges();
                }
            }
        }

        public int GetLastTempOrder(int transactionTypeId, string userId)
        {
            var lastTempOrder = _repository.GetAll().AsQueryable()
                .Where(x => x.TransactionTypeId == transactionTypeId && x.UserId == userId).OrderByDescending(o => o.BaseId).Take(1).Select(s => s.TempOrder).FirstOrDefault();
            return lastTempOrder;
        }
    }
}
