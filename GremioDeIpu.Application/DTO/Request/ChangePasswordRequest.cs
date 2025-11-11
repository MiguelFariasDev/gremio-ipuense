using System.ComponentModel.DataAnnotations;

namespace GremioDeIpu.Application.DTO.Request;

public record ChangePasswordRequest (
    [Required] Guid UserId,
    [Required] string CurrentPassword,
    [Required] string NewPassword
);