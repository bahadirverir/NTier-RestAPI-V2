
namespace Entities.RequestFeatures 
{
    public abstract class RequestParameters
    {
        private int _pageNumber = 1;
        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value < 1 ? 1 : value;
        }

        private int _pageSize = 10;

        protected virtual int MaxPageSize => 10;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value < 1 ? 10 : (value > MaxPageSize ? MaxPageSize : value);
        }

        public String? OrderBy { get; set; }
        public String? Fields { get; set; }
    }
}
