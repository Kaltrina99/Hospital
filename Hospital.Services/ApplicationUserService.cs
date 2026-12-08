using Hospital.Modals;
using Hospital.Repositories.Interfaces;
using Hospital.ViewModels;
using System.Linq.Expressions;

namespace Hospital.Services
{
    public class ApplicationUserService : IApplicationUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ApplicationUserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public PagedResult<ApplicationUserViewModel> GetAll(int PageNumber, int PageSize)
        {
            return GetPagedUsers(null, PageNumber, PageSize);
        }

        public PagedResult<ApplicationUserViewModel> GetAllDoctor(int PageNumber, int PageSize)
        {
            return GetPagedUsers(user => user.IsDoctor, PageNumber, PageSize);
        }

        public PagedResult<ApplicationUserViewModel> GetAllPatient(int PageNumber, int PageSize)
        {
            return GetPagedUsers(user => !user.IsDoctor, PageNumber, PageSize);
        }

        public PagedResult<ApplicationUserViewModel> SearchDoctor(int PageNumber, int PageSize, string Specility)
        {
            Expression<Func<ApplicationUser, bool>> filter = string.IsNullOrWhiteSpace(Specility)
                ? user => user.IsDoctor
                : user => user.IsDoctor &&
                          user.Specialist != null &&
                          user.Specialist.Contains(Specility);

            return GetPagedUsers(filter, PageNumber, PageSize);
        }

        private PagedResult<ApplicationUserViewModel> GetPagedUsers(
            Expression<Func<ApplicationUser, bool>>? filter,
            int pageNumber,
            int pageSize)
        {
            var query = _unitOfWork.GenericRepository<ApplicationUser>()
                .GetAll(filter, users => users.OrderBy(user => user.UserName));

            return PagedResult<ApplicationUserViewModel>.FromQuery(
                query, user => new ApplicationUserViewModel(user), pageNumber, pageSize);
        }
    }
}
