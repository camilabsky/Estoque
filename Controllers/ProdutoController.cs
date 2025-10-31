using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Estoque.Data;
using Estoque.Models;

namespace Estoque.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ProductsController : ControllerBase{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db)=>_db =db;

    // GET /api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> GetAll()
        => Ok(await _db.Produtos.OrderBy(s=>s.Id).ToListAsync());

    // GET /api/products/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Produto>> GetById(int id)
        => await _db.Produtos.FindAsync(id) is { } s ? Ok(s) : NotFound();

    // POST /api/products
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Produto p){
        if(!string.IsNullOrWhiteSpace(p.Nome) &&
            await _db.Produtos.AnyAsync(x=>x.Nome == p.Nome)){
                return Conflict(new {error = "Produto já cadastrado"});
            }
        if(p.Quantidade < 0){
            return BadRequest(new {error = "Quantidade deve ser maior ou igual a 0"});
        }
        _db.Produtos.Add(p);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof (GetById), new {id = p.Id}, p);
    }

    // PUT /api/products/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Produto p){
        p.Id = id;

         if(!string.IsNullOrWhiteSpace(p.Nome) &&
            await _db.Produtos.AnyAsync(x=>x.Nome == p.Nome && x.Id != id)){
                return Conflict(new {error = "Produto já cadastrado."});
            }

        if(p.Quantidade < 0){
            return BadRequest(new {error = "Quantidade deve ser maior ou igual a 0"});
        }

        if(!await _db.Produtos.AnyAsync(x=> x.Id == id)) return NotFound();

        _db.Entry(p).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return Ok();
    } 

    // DELETE /api/products/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete (int id){
        var p = await _db.Produtos.FindAsync(id);
        if(p is null) return NotFound();

        _db.Produtos.Remove(p);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}