using Microsoft.AspNetCore.Mvc;
using WebAPIProje.Model;
using Microsoft.EntityFrameworkCore;

    namespace WebAPIProje.Controllers
   { 
            [ApiController]
            [Route("[controller]")]
            public class SeffaflikController : ControllerBase
            {
                private readonly SeffaflikDbContext _context;
                public SeffaflikController(SeffaflikDbContext context)
                {
                    _context = context;
                }

                [HttpPost]
                public List<SeffaflikDto> PostSeffaflik(SeffaflikRequest request)
                {

                    var data = _context.Seffaflik
                        .Where(x => x.ProfilAboneGrubu == request.ProfilAboneGrubu && x.SayacOkumaTipi == request.SayacOkumaTipi)
                        .ToList();
                    return data;
                 }

    }
}

