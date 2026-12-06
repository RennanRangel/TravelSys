namespace ProjetoHotelAviao.Models.ViewModels;

/// <summary>
/// ViewModel para atualização parcial do perfil do usuário via AJAX (Account/UpdateProfile).
/// Movido de AccountController.cs para cá — Models de request não pertencem ao Controller.
/// </summary>
public class ProfileUpdateModel
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? DateOfBirth { get; set; }
    public string? Email { get; set; }
    public string? CurrentPassword { get; set; }
    public string? NewPassword { get; set; }
}
