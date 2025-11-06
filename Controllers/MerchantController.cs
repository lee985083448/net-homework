using Microsoft.AspNetCore.Mvc;
using SZM_2401338078.Models;
using SZM_2401338078.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SZM_2401338078.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MerchantController : ControllerBase
{
    private readonly IMerchantService _merchantService;

    public MerchantController(IMerchantService merchantService)
    {
        _merchantService = merchantService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Merchant>>> GetAll()
    {
        var merchants = await _merchantService.GetAllMerchantsAsync();
        return Ok(merchants);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Merchant>> GetById(int id)
    {
        var merchant = await _merchantService.GetMerchantByIdAsync(id);
        if (merchant == null)
        {
            return NotFound();
        }
        return Ok(merchant);
    }

    [HttpPost]
    public async Task<ActionResult<Merchant>> Create(Merchant merchant)
    {
        var createdMerchant = await _merchantService.AddMerchantAsync(merchant);
        return CreatedAtAction(nameof(GetById), new { id = createdMerchant.Id }, createdMerchant);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Merchant>> Update(int id, Merchant merchant)
    {
        if (id != merchant.Id)
        {
            return BadRequest();
        }
        var updatedMerchant = await _merchantService.UpdateMerchantAsync(merchant);
        return Ok(updatedMerchant);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult>
    Delete(int id)
    {
        var success = await _merchantService.DeleteMerchantAsync(id);
        if (!success)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpGet("search/{name}")]
    public async Task<ActionResult<IEnumerable<Merchant>>> SearchByName(string name)
    {
        var merchants = await _merchantService.SearchMerchantsByNameAsync(name);
        return Ok(merchants);
    }
}