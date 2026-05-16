using APBD_C5.Data;
using APBD_C5.DTOs;
using APBD_C5.Models;

namespace APBD_C5.Service;

using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class PCService : IPCService
{
    private readonly AppDbContext _context;

    public PCService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PCDto>> GetAllPCs()
    {
        return await _context.PCs
            .Select(pc => new PCDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<PCComponentResponseDto>> GetPCComponents(int id)
    {
        var pcExists = await _context.PCs.AnyAsync(p => p.Id == id);
        if (!pcExists)
        {
            return null; 
        }

        return await _context.PCComponents
            .Include(pcc => pcc.Component)
            .Where(pcc => pcc.PCId == id)
            .Select(pcc => new PCComponentResponseDto
            {
                ComponentCode = pcc.ComponentCode,
                ComponentName = pcc.Component.Name,
                Amount = pcc.Amount
            })
            .ToListAsync();
    }

    public async Task<PCDto> CreatePC(PCRequestDto request)
    {
        var newPC = new PC
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        _context.PCs.Add(newPC);
        await _context.SaveChangesAsync();

        return new PCDto
        {
            Id = newPC.Id,
            Name = newPC.Name,
            Weight = newPC.Weight,
            Warranty = newPC.Warranty,
            CreatedAt = newPC.CreatedAt,
            Stock = newPC.Stock
        };
    }

    public async Task<bool> UpdatePC(int id, PCRequestDto request)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null)
        {
            return false;
        }

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletePC(int id)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null)
        {
            return false;
        }

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}