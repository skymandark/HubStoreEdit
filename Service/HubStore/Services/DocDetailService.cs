using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using Microsoft.AspNetCore.Http;

namespace Service.HubStore.Services
{
    public class DocDetailService : BaseService<DocDetail>, IDocDetailService
    {
        private readonly IDocHeaderService _docHeaderService;
        private readonly ITransactionTypeService _transactionTypeService;

        public DocDetailService(IRepository<DocDetail> repository, IDocHeaderService docHeaderService, ITransactionTypeService transactionTypeService) : base(repository)
        {
            _docHeaderService = docHeaderService;
            _transactionTypeService = transactionTypeService;
        }

        public int UploadFiles(IList<IFormFile> files, int? docId, int transactionType, string userName, string ipAddress)
        {
            if (docId == null)
            {
                try
                {
                    var docHeaderId = _docHeaderService.GetMaxId();
                    var header = new DocHeader()
                    {
                        BaseId = docHeaderId,
                        TransactionTypeId = transactionType,
                        ActionDate = DateTime.Now,
                        ActionType = "I",
                        DocHeaderId = null,
                        Hide = false,
                        Notes = null,
                        UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";")
                    };

                    _docHeaderService.Insert(header);

                    foreach (var file in files)
                    {
                        var docDetail = new DocDetail();
                        MemoryStream ms = new MemoryStream();
                        file.CopyTo(ms);
                        docDetail.BaseId = _repository.GetMaxId();
                        docDetail.Doc = ms.ToArray();
                        docDetail.FileName = file.FileName;
                        docDetail.FileType = file.ContentType;
                        docDetail.HeaderId = docHeaderId;
                        docDetail.ActionType = "I";
                        docDetail.DocHeaderId = null;
                        docDetail.Hide = false;
                        docDetail.Notes = null;
                        docDetail.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                        ms.Close(); ;
                        ms.Dispose();
                        _repository.Insert(docDetail);
                        _repository.SaveChanges();
                    }

                    return docHeaderId;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return 0; // لم يتم الرفع بنجاح
                }
            }
            else
            {
                try
                {
                    foreach (var file in files)
                    {
                        var docDetail = new DocDetail();
                        MemoryStream ms = new MemoryStream();
                        file.CopyTo(ms);
                        docDetail.BaseId = _repository.GetMaxId();
                        docDetail.Doc = ms.ToArray();
                        docDetail.FileName = file.FileName;
                        docDetail.FileType = file.ContentType;
                        docDetail.HeaderId = docId.GetValueOrDefault();
                        docDetail.ActionType = "I";
                        docDetail.DocHeaderId = null;
                        docDetail.Hide = false;
                        docDetail.Notes = null;
                        docDetail.UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";");
                        ms.Close(); ;
                        ms.Dispose();
                        _repository.Insert(docDetail);
                        _repository.SaveChanges();
                    }

                    return docId.GetValueOrDefault();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return 0; // لم يتم الرفع بنجاح
                }
            }

        }

        public List<DocDetailVm> GetPhotos(int docHeaderId)
        {
            var photosList = new List<DocDetailVm>();
            var files = _repository.GetAll().AsQueryable().Where(x => x.HeaderId == docHeaderId).ToList();
            foreach (var file in files)
            {
                var docDetail = new DocDetailVm();
                var imageBase64Data = Convert.ToBase64String(file.Doc);
                var imageDataUrl = $"data:image/jpg;base64,{imageBase64Data}";
                docDetail.FileId = file.BaseId;
                docDetail.FileName = file.FileName;
                docDetail.FileUrl = imageDataUrl;
                photosList.Add(docDetail);
            }

            return photosList;
        }
    }
}
