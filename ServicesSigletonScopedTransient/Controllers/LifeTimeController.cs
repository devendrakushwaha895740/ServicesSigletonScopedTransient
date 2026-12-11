using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServicesSigletonScopedTransient.Services;

namespace ServicesSigletonScopedTransient.Controllers
{
    //Testing by Devendra 
    [Route("api/[controller]")]
    [ApiController]
    public class LifeTimeController : ControllerBase
    {
        public readonly IMyServices _Services1;
        public readonly IMyServices _Services2;

        public LifeTimeController(IMyServices service1,IMyServices service2)
        {
            _Services1 = service1;
            _Services2 = service2;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                Service1 = _Services1.GetInstanceID(),
                Service2 = _Services2.GetInstanceID()
            });
        }
    }
}
