using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoHotelAviao.Models;

/// <summary>
/// Armazena referência mascarada do cartão do usuário.
/// NUNCA salvamos o número completo, CVV/CVC ou dados sensíveis completos.
/// Apenas os últimos 4 dígitos e a bandeira são persistidos.
/// </summary>
public class UserCard
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty; 

    [Required]
    public string CardHolderName { get; set; } = string.Empty;

    /// <summary>
    /// Armazena APENAS os últimos 4 dígitos do cartão (ex: "4321").
    /// Nunca o número completo.
    /// </summary>
    [Required]
    [MaxLength(4)]
    public string LastFourDigits { get; set; } = string.Empty;

    [Required]
    public string ExpiryDate { get; set; } = string.Empty;

    // CVC NUNCA deve ser persistido — PCI-DSS proíbe explicitamente.

    [Required]
    public string Country { get; set; } = string.Empty;
    
    public string CardType { get; set; } = "Visa"; 
}
