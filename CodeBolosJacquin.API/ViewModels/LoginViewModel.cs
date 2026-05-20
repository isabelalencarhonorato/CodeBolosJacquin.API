using System.ComponentModel.DataAnnotations;

namespace CodeBolosJacquin.API.ViewModels
{
    public class LoginViewModel
    {
        [EmailAddress] // Valida os dados de Email
        [Required(ErrorMessage = "o Email é obrigatório")]
        public required string Email { get; set; } // = null! isso significa que é diferente de null, pode substituir o reqired

        [Required(ErrorMessage = "A Senha é obrigatória")]

        public string Senha { get; set; } = null!;

    }
}
