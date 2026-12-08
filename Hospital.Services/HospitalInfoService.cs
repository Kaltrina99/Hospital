using Hospital.Modals;
using Hospital.Repositories.Interfaces;
using Hospital.ViewModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Services
{
    public class HospitalInfoService : IHospitalInfo
    {
        private IUnitOfWork _unitOfWork { get; set; }
        public HospitalInfoService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
       
        public PagedResult<HospitalInfoViewModel> GetAll(int pageNumber, int pageSize)
        {
            var query = _unitOfWork.GenericRepository<HospitalInfo>()
                .GetAll(orderBy: hospitals => hospitals.OrderBy(hospital => hospital.Id));

            return PagedResult<HospitalInfoViewModel>.FromQuery(
                query, hospital => new HospitalInfoViewModel(hospital), pageNumber, pageSize);
        }

        public HospitalInfoViewModel? GetHospitalById(int HospitalId)
        {
            var model = _unitOfWork.GenericRepository<HospitalInfo>().GetById(HospitalId);
            if (model == null)
            {
                return null;
            }

            var vm=new HospitalInfoViewModel(model);
            return vm;
        }

        public void UpdateHospitalInfo(HospitalInfoViewModel hospitalInfo)
        {
            var model = new HospitalInfoViewModel().ConvertViewModel(hospitalInfo);
            var ModelById=_unitOfWork.GenericRepository<HospitalInfo>().GetById(model.Id);
            ModelById.Name= hospitalInfo.Name;
            ModelById.Type = hospitalInfo.Type;
            ModelById.City= hospitalInfo.City;
            ModelById.Country = hospitalInfo.Country;
            ModelById.PinCode= hospitalInfo.PinCode;
            _unitOfWork.GenericRepository<HospitalInfo>().Update(ModelById);
            _unitOfWork.Save();
        }

        public void InsertHospitalInfo(HospitalInfoViewModel hospitalInfo)
        {
            var model = new HospitalInfoViewModel().ConvertViewModel(hospitalInfo);
            _unitOfWork.GenericRepository<HospitalInfo>().Add(model);
            _unitOfWork.Save();
        }

        public void DeleteHospitalInfo(int id)
        {
           var model=_unitOfWork.GenericRepository<HospitalInfo>().GetById(id);
            _unitOfWork.GenericRepository<HospitalInfo>().Delete(model);
            _unitOfWork.Save();
        }

        public IEnumerable GetAll()
        {
           return _unitOfWork.GenericRepository<HospitalInfo>().GetAll().ToList();
        }
    }
}
