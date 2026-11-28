using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public record ProductDto(
    int Id,              
    string ProductName,
    decimal Price,
    string Description,
    string ImageName,   
    string CategoryName);
}