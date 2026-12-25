using System.Security.Cryptography;
using ConnectingWithMongoDB.DTOs;
using ConnectingWithMongoDB.Implementations;
using ConnectingWithMongoDB.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ConnectingWithMongoDB.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(IUnitOfWork _uow) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var products = await _uow.ProductRepository.GetAllAsync(cancellationToken);
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id, CancellationToken cancellationToken)
    {
        var product = await _uow.ProductRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
            return NotFound();
        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        ProductDto request,
        CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price
        };

        await _uow.ProductRepository.CreateAsync(product, cancellationToken);

        return CreatedAtAction(
            nameof(Get),
            new { id = product.Id },
            product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, ProductDto productDto, CancellationToken cancellationToken)
    {
        //! BAD LOGIC !!, makes a new id !!!!!!!!!!!
        var product = new Product
        {
            Name = productDto.Name,
            Price = productDto.Price
        };
        var updated = await _uow.ProductRepository.UpdateAsync(id, product, cancellationToken);
        if (!updated)
            return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(string id, CancellationToken cancellationToken)
    {
        var deleted = await _uow.ProductRepository.DeleteAsync(id, cancellationToken);
        if (!deleted)
            return NotFound();
        return NoContent();
    }
}
