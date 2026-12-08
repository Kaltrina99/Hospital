using Hospital.Modals;
using Hospital.Repositories.Interfaces;
using Hospital.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Services
{
    public class ContactService :IContactService
    {
        private IUnitOfWork _unitOfWork { get; set; }
        public ContactService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public PagedResult<ContactViewModel> GetAll(int pageNumber, int pageSize)
        {
            var query = _unitOfWork.GenericRepository<Contact>()
                .GetAll(includeProperties: "Hospital", orderBy: contacts => contacts.OrderBy(contact => contact.Id));

            return PagedResult<ContactViewModel>.FromQuery(
                query, contact => new ContactViewModel(contact), pageNumber, pageSize);
        }

        public ContactViewModel? GetContactById(int ContactId)
        {
            var model = _unitOfWork.GenericRepository<Contact>().GetById(ContactId);
            if (model == null)
            {
                return null;
            }
            var vm = new ContactViewModel(model);
            return vm;
        }

        public void UpdateContact(ContactViewModel Contact)
        {
            var model = new ContactViewModel().ConvertViewModel(Contact);
            var ModelById = _unitOfWork.GenericRepository<Contact>().GetById(model.Id);
            ModelById.Id = model.Id;
            ModelById.Email = Contact.Email;
            ModelById.Phone= Contact.Phone;
            ModelById.HospitalId = Contact.HospitalId;
            _unitOfWork.GenericRepository<Contact>().Update(ModelById);
            _unitOfWork.Save();
        }

        public void InsertContact(ContactViewModel Contact)
        {
            var model = new ContactViewModel().ConvertViewModel(Contact);
            _unitOfWork.GenericRepository<Contact>().Add(model);
            _unitOfWork.Save();
        }

        public void DeleteContact(int id)
        {
            var model = _unitOfWork.GenericRepository<Contact>().GetById(id);
            _unitOfWork.GenericRepository<Contact>().Delete(model);
            _unitOfWork.Save();
        }
        
    }

}
