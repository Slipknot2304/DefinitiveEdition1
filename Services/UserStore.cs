using DefinitiveEdition1.Models;

namespace DefinitiveEdition1.Services
{
    public class UserStore
    {
        public static List<RegisterRequest> Users { get; set; } = new List<RegisterRequest>();
    }
}
