using RentACar.Business.Abstract;
using RentACar.DataAccess.Abstract; 
using RentACar.Core.Entities;
using RentACar.Core.Utilities.Results; // Result 

namespace RentACar.Business.Concrete
{
    public class CustomerManager : ICustomerService
    {
        // 1. KURAL: Context yasak! Sadece DataAccess arayüzü (ICustomerDal) konuşur.
        private readonly ICustomerDal _customerDal;

        public CustomerManager(ICustomerDal customerDal)
        {
            _customerDal = customerDal;
        }

        public IDataResult<List<Customer>> GetAll()
        {
            return new SuccessDataResult<List<Customer>>(_customerDal.GetAllAsync().Result, "Müşteriler başarıyla listelendi.");
        }

        public IDataResult<Customer> GetById(int id)
        {
            return new SuccessDataResult<Customer>(_customerDal.GetByIdAsync(id).Result);
        }

        public IResult Add(Customer customer)
        {
            // Gümrük Kapısı: iş kuralları (Validation) buraya yazılır.
            if (customer.FirstName.Length < 2)
            {
                return new ErrorResult("Müşteri adı en az 2 karakter olmalıdır! Kayıt reddedildi.");
            }

            _customerDal.AddAsync(customer).Wait();
            return new SuccessResult("Müşteri başarıyla eklendi.");
        }

        public IResult Update(Customer customer)
        {
            _customerDal.Update(customer);
            return new SuccessResult("Müşteri başarıyla güncellendi.");
        }

        public IResult Delete(Customer customer)
        {
            // Silmeden önce gerçekten böyle biri var mı kontrol et!
            var checkCustomer = _customerDal.GetByIdAsync(customer.Id).Result;
            if (checkCustomer == null)
            {
                return new ErrorResult("Böyle bir müşteri bulunamadı! Silme işlemi iptal edildi.");
            }

            _customerDal.Delete(customer);
            return new SuccessResult("Müşteri sistemden silindi.");
        }
    }
}