using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

[Route("api/[controller]")]
[ApiController]
public class VendorsController : ControllerBase
{
    private readonly AppDbContext _context;

    public VendorsController(AppDbContext context)
    {
        _context = context;
    }

    // 1️⃣ Add Vendor (Onboarding)
    [HttpPost]
    public async Task<IActionResult> AddVendor(Vendor vendor)
    {
        _context.Vendors.Add(vendor);
        await _context.SaveChangesAsync();
        return Ok(vendor);
    }

    // 2️⃣ Get All Vendors
    [HttpGet]
    public async Task<IActionResult> GetVendors()
    {
        return Ok(await _context.Vendors.ToListAsync());
    }

    // 3️⃣ Update Vendor Status
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var vendor = await _context.Vendors.FindAsync(id);
        if (vendor == null) return NotFound();

        vendor.Status = status;
        await _context.SaveChangesAsync();
        return Ok(vendor);
    }

    // 4️⃣ Search & Filter
    [HttpGet("search")]
    public async Task<IActionResult> Search(string? category, string? status)
    {
        var query = _context.Vendors.AsQueryable();

        if (!string.IsNullOrEmpty(category))
            query = query.Where(v => v.Category == category);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(v => v.Status == status);

        return Ok(await query.ToListAsync());
    }
}