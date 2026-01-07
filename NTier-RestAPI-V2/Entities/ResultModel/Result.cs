using Entities.ErrorModel;

namespace Entities.ResultModel
{
    public class Result<T>
    {
        public bool IsSuccess { get; private set; }        // İşlem başarılı mı?
        public T? Value { get; private set; }             // Başarılıysa veri
        public ErrorDetails? Error { get; private set; }  // Başarısızsa hata detayları

        private Result() { } // private ctor, factory metodları kullanacağız

        // Başarılı sonuç için factory method
        public static Result<T> Success(T value) => new Result<T>
        {
            IsSuccess = true,
            Value = value
        };

        // Başarısız sonuç için factory method
        public static Result<T> Failure(ErrorDetails error) => new Result<T>
        {
            IsSuccess = false,
            Error = error
        };
    }
}
