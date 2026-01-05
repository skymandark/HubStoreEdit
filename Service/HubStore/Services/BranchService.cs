using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.Helpers;
using Service.HubStore.Helpers;
using System.Linq;

namespace Service.HubStore.Services
{
    public class BranchService : BaseService<Branch>, IBranchService
    {
        public BranchService(IRepository<Branch> repository) : base(repository)
        {
            _repository = repository;
        }


        public IEnumerable<BranchDto> GetAllBranches()
        {
            var query = _repository.GetAll(); // نفترض IQueryable<Branch>

            var list = query.Select(b => new BranchDto
            {
                BaseId = b.BaseId,
                NameArab = b.Name_Arab,
                NameEng = b.Name_Eng,
                BranchTypeId = b.BranchTypeId,
                CityId = b.CityId,
                DistrictId = b.DistrictId,
                Address = b.Address,
                Phone = b.Phone,
                Email = b.Email,
                NoReplenishment = b.NoReplenishment,
                DeliveryHour = b.DeliveryHour,
                Expire = b.Expire,
                BranchClassificationId = b.BranchClassificationId,
                MainBranchId = b.MainBranchId
            }).ToList();

            return list;
        }
    }
}
