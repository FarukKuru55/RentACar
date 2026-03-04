using RentACar.Business.Abstract;
using RentACar.DataAccess.Abstract; 
using RentACar.Core.Entities;
using RentACar.Core.Utilities.Results;

namespace RentACar.Business.Concrete
{
    public class BrandManager : IBrandService
    {
        private readonly IBrandDal _brandDal;

        public BrandManager(IBrandDal brandDal)
        {
            _brandDal = brandDal;
        }

        public IDataResult<List<Brand>> GetAll()
        {
            // .Result diyerek arka planda çalışan (async) veriyi bekleyip alıyoruz.
            return new SuccessDataResult<List<Brand>>(_brandDal.GetAllAsync().Result, "Markalar listelendi.");
        }

        public IDataResult<Brand> GetById(int id)
        {
            return new SuccessDataResult<Brand>(_brandDal.GetByIdAsync(id).Result);
        }

        public IResult Add(Brand brand)
        {
            // Marka adı en az 2 harf olmalı!
            if (brand.Name.Length < 2)
            {
                return new ErrorResult("Marka ismi en az 2 karakter olmalıdır!");
            }

            _brandDal.AddAsync(brand).Wait(); // .Wait() ile kaydetmeyi bekliyoruz
            return new SuccessResult("Marka başarıyla eklendi.");
        }

        public IResult Update(Brand brand)
        {
            _brandDal.Update(brand);
            return new SuccessResult("Marka güncellendi.");
        }

        public IResult Delete(Brand brand)
        {
            // Önce böyle bir marka var mı diye bakıyoruz
            var checkBrand = _brandDal.GetByIdAsync(brand.Id).Result;
            if (checkBrand == null) return new ErrorResult("Silinecek marka bulunamadı!");

            _brandDal.Delete(brand);
            return new SuccessResult("Marka silindi.");
        }
    }
}