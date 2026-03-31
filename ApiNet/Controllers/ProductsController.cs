using ApiNet.DTOs;
using ApiNet.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiNet.Controllers;

[Route("products")]
public class ProductsController(ProductService productService) : BaseController
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(productService.GetAll());
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        var product = productService.GetById(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { message = "The product name is required." });
        }

        if (request.Price <= 0)
        {
            return BadRequest(new { message = "The price must be greater than zero." });
        }

        var product = productService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] UpdateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { message = "The product name is required." });
        }

        if (request.Price <= 0)
        {
            return BadRequest(new { message = "The price must be greater than zero." });
        }

        var updated = productService.Update(id, request);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var removed = productService.Delete(id);
        return removed ? NoContent() : NotFound();
    }
}
