using Otel.Models.Messages;

namespace Otel.BusinessLayer.Results
{
    public class BusinessLayerResult<T> where T : class
    {
        public BusinessLayerResult()
        {
            Errors = new List<ErrorMessageObj>();
        }

        public List<ErrorMessageObj> Errors { get; set; }

        public T Result { get; set; }

      
        public void AddError(ErrorMessageCode code, string message)
        {
            Errors.Add(new ErrorMessageObj() { Code = code, Message = message });
        }
    }
}
