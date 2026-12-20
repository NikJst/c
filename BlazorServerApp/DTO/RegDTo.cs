using System.ComponentModel.DataAnnotations;

[AttributeUsage(AttributeTargets.Property)]
public sealed class NotEqualToAttribute(string otherProperty) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var property = validationContext.ObjectType.GetProperty(otherProperty)
            ?? throw new InvalidOperationException($"Property '{otherProperty}' was not found.");
        var otherValue = property.GetValue(validationContext.ObjectInstance);

        if (value is string currentValue &&
            otherValue is string otherString &&
            !string.IsNullOrWhiteSpace(currentValue) &&
            string.Equals(currentValue, otherString, StringComparison.OrdinalIgnoreCase))
        {
            return new ValidationResult(ErrorMessage);
        }

        return ValidationResult.Success;
    }
}
[AttributeUsage(AttributeTargets.Property)]
public sealed class MinUniqueCharsAttribute(int minUniqueChars) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        //за пустоту отвечает только [Required], чтобы при пустом поле пользователь не видел сразу две ошибки
        var str = value as string;
        if (!string.IsNullOrEmpty(str))
        {
            var uniqueCount = str.Distinct().Count();
            if (uniqueCount < minUniqueChars)
            {
                //  в validationContext.MemberName автоматически лежит строка "Password"
                var memberNames = validationContext.MemberName != null
                    ? new[] { validationContext.MemberName } // конструктор ValidationResult требует массива new[]
                    : null;

                //   memberNames передать чтобы blazor знал под каким именно <InputText> показать красный текст
                return new ValidationResult(ErrorMessage ?? $"Пароль должен содержать минимум {minUniqueChars} уникальных символов",
                    memberNames
                );
            }
        }

        return ValidationResult.Success;
    }
}


public record RegisterInputModel
{
    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [StringLength(20, MinimumLength = 5, ErrorMessage = "Имя должно быть от 5 до 20 символов")]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Логин может содержать только латинские буквы, цифры и _")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "Пароль должен быть не менее 6 символов")]
    [NotEqualTo(nameof(Username), ErrorMessage = "Имя пользователя и пароль не должны совпадать")]

    [MinUniqueChars(3, ErrorMessage = "Пароль должен содержать минимум 3 разных символа")]

    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
    public string ConfirmPassword { get; set; } = string.Empty;
}