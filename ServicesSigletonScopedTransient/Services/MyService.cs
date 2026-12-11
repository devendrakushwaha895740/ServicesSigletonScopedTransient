
namespace ServicesSigletonScopedTransient.Services
{
    public class MyService : IMyServices
    {

        public readonly Guid _id;

        public MyService()
        {
            _id = Guid.NewGuid();
        }
        public Guid GetInstanceID()
        {
            return _id;
        }
    }
}
