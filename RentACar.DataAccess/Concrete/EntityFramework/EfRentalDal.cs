using RentACar.Core.Entities;
using RentACar.DataAccess.Abstract;
using RentACar.Core.DTOs; 
using System.Linq;
using System.Collections.Generic; 

namespace RentACar.DataAccess.Concrete.EntityFramework
{
    public class EfRentalDal : EfEntityRepositoryBase<Rental, RentACarContext>, IRentalDal
    {
        public EfRentalDal(RentACarContext context) : base(context)
        {
        }

        public List<RentalDetailDto> GetRentalDetails()
        {
            var result = from r in _context.Rentals
                         join c in _context.Cars on r.CarId equals c.Id
                         join cust in _context.Customers on r.CustomerId equals cust.Id
                         select new RentalDetailDto
                         {
                             Id = r.Id,
                             CarPlate = c.Plate,
                             CustomerName = cust.FirstName + " " + cust.LastName,
                             RentDate = r.RentDate,
                             ReturnDate = r.ReturnDate
                         };
            return result.ToList();
        }
    }
}