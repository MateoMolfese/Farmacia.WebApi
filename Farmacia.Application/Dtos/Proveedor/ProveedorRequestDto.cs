using System.ComponentModel.DataAnnotations;

namespace Farmacia.Application.Dtos.Proveedor
{
    public class ProveedorRequestDto
    {
        [Required]
        [StringLength(100)]
        public string RazonSocial { get; set; }
        [StringLength(14, ErrorMessage = "El telefono no puede tener mas de 14 caracteres")]
        [RegularExpression(@"^(\+?\d{8,13})?$", ErrorMessage = "El telefono debe tener entre 8 y 13 numeros (con + opcional) o quedar vacio")]
        public string Telefono { get; set; }
        [StringLength(150)]
        public string Email { get; set; }
    }
}
