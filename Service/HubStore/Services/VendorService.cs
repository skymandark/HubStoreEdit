using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;

namespace Service.HubStore.Services
{
    public class VendorService : BaseService<Vendor> , IVendorService
    {
        public VendorService(IRepository<Vendor> repository) : base(repository)
        {
        }

        // Get All Vendors
        public IQueryable<VendorsVm> GetAllVendors()
        {
            var vendors = _repository.GetAll().AsQueryable().Select(x => new VendorsVm
            {
                BaseId = x.BaseId,
                NameArab = x.NameArab,
                NameEng = x.NameEng,
                VendorCode = x.VendorCode
            });
            return vendors;
        }



        // Add or Edit Vendor 
        public SuccessMessageDto AddNewVendor(VendorsVm vendorsVm, string userName, string ipAddress)
        {
            var successModel = new SuccessMessageDto();
            if (vendorsVm.BaseId == 0)
            {
                successModel = InsertNewVendor(vendorsVm, userName, ipAddress);

            }

            else
            {
                successModel = EditVendor(vendorsVm, userName, ipAddress);
            }
            return successModel;
        }



        // Add New Vendor
        public SuccessMessageDto InsertNewVendor(VendorsVm vendorsVm, string userName, string ipAddress)
        {
            var successModel = new SuccessMessageDto();


            var model = new Vendor();
            model.BaseId = _repository.GetMaxId();
            model.NameArab = vendorsVm.NameArab;
            model.NameEng = vendorsVm.NameEng;
            model.VendorCode = vendorsVm.VendorCode;


            try
            {
                _repository.Insert(model);
                _repository.SaveChanges();
                successModel.Success = true;
                successModel.Message = "تم إضافة المصنع بنجاح بكود رقم " + model.BaseId;
            }
            catch (Exception e)
            {
                successModel.Success = false;
                successModel.Message = "نأسف لقد حدث خطأ اثناء الإضافة";
            }

            return successModel;
        }


        // Edit Vendor
        public SuccessMessageDto EditVendor(VendorsVm vendorsVm, string userName, string ipAddress)
        {
            var successModel = new SuccessMessageDto();

            var model = _repository.GetAll().AsQueryable().Where(x => x.BaseId == vendorsVm.BaseId).FirstOrDefault();

            if (model != null)
            {
                model.NameArab = vendorsVm.NameArab;
                model.NameEng = vendorsVm.NameEng;
                model.VendorCode = vendorsVm.VendorCode;
            }

            try
            {
                _repository.Update(model);
                _repository.SaveChanges();
                successModel.Success = true;
                successModel.Message = "تم تعديل بيانات المصنع بنجاح بكود رقم " + model.BaseId;
            }
            catch (Exception e)
            {
                successModel.Success = false;
                successModel.Message = "نأسف لقد حدث خطأ اثناء التعديل";
            }

            return successModel;
        }

        public SuccessMessageDto DeleteVendor(int id)
        {

            var successModel = new SuccessMessageDto();
            var vendorInDb = _repository.GetAll().AsQueryable().FirstOrDefault(x => x.BaseId == id);
            if (vendorInDb != null)
            {
                try
                {
                    _repository.Delete(vendorInDb);
                    _repository.SaveChanges();

                    successModel.Success = true;
                    successModel.Message = "تم حذف المصنع بنجاح ";

                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    successModel.Success = false;
                    successModel.Message = "نأسف لقد حدث خطأ اثناء الحذف";

                }


            }

            else
            {
                successModel.Success = false;
                successModel.Message = "نأسف لقد حدث خطأ اثناء الحذف";
            }
            return successModel;
        }
    }
}
