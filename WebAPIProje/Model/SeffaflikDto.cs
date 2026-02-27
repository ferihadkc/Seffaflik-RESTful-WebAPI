using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPIProje.Model
{
    public class SeffaflikDto
    {
            public int Id { get; set; }//Primary Key
            public int DagitimId { get; set; }

            public string ProfilAboneGrubu { get; set; }= string.Empty;

            public string SayacOkumaTipi { get; set; }= string.Empty;

            public double? Multiplier { get; set; }

            public DateTimeOffset? Period { get; set; }

            public DateTimeOffset? Time { get; set; }
        

    }
}
