using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using Microsoft.AspNetCore.Http;

namespace CoreOne.HubStore.Contracts
{
    public interface IDocDetailService : IBaseService<DocDetail>
    {
        int UploadFiles(IList<IFormFile> files, int? docId, int transactionType , string userName , string ipAddress);
        List<DocDetailVm> GetPhotos(int docHeaderId);
    }
}
