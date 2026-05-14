namespace DefinitiveEdition1.Models
{
    public class RegisterRequest
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string Nickname { get; set; }


        // Valdacion de email
        public bool IsValidEmail() 
        { 
            return Email != null && Email.Contains("@") && Email.Contains(".com"); 
        }

        public bool IsValidPassword() 
        { 
            return Password != null && Password == ConfirmPassword;
        }

    }
}
