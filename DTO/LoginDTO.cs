using System.ComponentModel.DataAnnotations;

public class LoginDto
{
    [Required(ErrorMessage = "Имя пользователя обязательно для заполнения")]
    public string Username { get; set; }

    // [Required, EmailAddress]
    // public string Email { get; set; }

    [Required]
    public string Password { get; set; }
}