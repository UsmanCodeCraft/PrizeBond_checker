using Microsoft.AspNetCore.Identity;

namespace Prizbo.Entities
{
    public partial class Role : IdentityRole<int>
    {
        public string Description { get; set; }
    }
}
