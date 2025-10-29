using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Comment
{
    public class UpdateCommentRequestDto
    {
        [Required]
        [MinLength(5, ErrorMessage = "Title mus be biger than 5 chars")]
        [MaxLength(80, ErrorMessage = "Title can not be over 80 chars")]
        public string Title { get; set; } = string.Empty;
        [Required]
        [MinLength(3, ErrorMessage = "Content mus be biger than 5 chars")]
        [MaxLength(280, ErrorMessage = "Content can not be over 280 chars")]
        public string Content { get; set; } = string.Empty;
    }
}