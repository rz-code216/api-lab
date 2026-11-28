using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{

    public record OrderCreateDto(
    [Required, MinLength(1)] List<OrderItemDto> OrderItems
);
    public record OrderDtoGet(
    int Id,
    DateOnly Date,
    decimal OrderSum,
    List<OrderItemDto> OrderItems
);

    public record OrderItemDto(
        string ProductName,
        int Quantity
    );
}
