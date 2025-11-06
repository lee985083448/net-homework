using Microsoft.EntityFrameworkCore;
using SZM_2401338078.Data;
using SZM_2401338078.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace SZM_2401338078.Services;

public class MerchantService : IMerchantService
{
    private readonly AppDbContext _context;

    public MerchantService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SZM_2401338078.Models.Merchant>> GetAllMerchantsAsync()
    {
        return await _context.Merchants.ToListAsync();
    }

    public async Task<SZM_2401338078.Models.Merchant> GetMerchantByIdAsync(int id)
        {
            return await _context.Merchants.FindAsync(id) ?? throw new KeyNotFoundException($"Merchant with id {id} not found");
        }

    public async Task<SZM_2401338078.Models.Merchant> AddMerchantAsync(SZM_2401338078.Models.Merchant merchant)
    {
        _context.Merchants.Add(merchant);
        await _context.SaveChangesAsync();
        return merchant;
    }

    public async Task<SZM_2401338078.Models.Merchant> UpdateMerchantAsync(SZM_2401338078.Models.Merchant merchant)
    {
        _context.Entry(merchant).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return merchant;
    }

    public async Task<bool> DeleteMerchantAsync(int id)
    {
        var merchant = await _context.Merchants.FindAsync(id);
        if (merchant == null)
        {
            return false;
        }
        _context.Merchants.Remove(merchant);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<SZM_2401338078.Models.Merchant>> SearchMerchantsByNameAsync(string name)
    {
        return await _context.Merchants
            .Where(m => m.Name.Contains(name))
            .ToListAsync();
    }
}