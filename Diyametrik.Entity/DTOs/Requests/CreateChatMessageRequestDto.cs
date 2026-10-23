using System.ComponentModel.DataAnnotations;

namespace Diyametrik.Entity.DTOs.Requests
{
    public sealed record CreateChatMessageRequestDto
    {
        [Required(ErrorMessage = "Sohbet bilgisi eksik. Lütfen sayfayı yenileyin.")]
        public Guid? ConversationId { get; init; }

        [Required(ErrorMessage = "Sorunuzu yazın.")]
        [StringLength(500, ErrorMessage = "Soru en fazla 500 karakter olabilir.")]
        public string Question { get; init; } = null!;
    }
}
