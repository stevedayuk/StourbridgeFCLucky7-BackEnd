using System.ComponentModel.DataAnnotations;

namespace StourbridgeFc.Lucky7.Api.DataTransferObjects;

public class UpdateUserBankDetailsDto
{
    public string VerificationCode { get; set; }
    [MaxLength(6)] 
    public string BankSortCode { get; set; } = null!;
    [MaxLength(8)] 
    public string BankAccountNumber { get; set; } = null!;
    [MaxLength(18)]
    public string? BankAccountReference { get; set; }
}