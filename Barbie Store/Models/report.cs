using Microsoft.EntityFrameworkCore;

namespace Barbie_Store.Models
{

    [Keyless]
    public class report
    {
        public string? custname { get; set; }
        public int? total { get; set; }
    }
}