using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.HubStore.Services
{
    public class ImportTypeService : BaseService<ImportType>,IImportTypeService
    {
        public ImportTypeService(IRepository<ImportType> repository) : base(repository)
        {
            _repository = repository;
        }
    }
}
