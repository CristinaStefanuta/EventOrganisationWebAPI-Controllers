using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventOrganisationWebAPIapp.Data;
using EventOrganisationWebAPIapp.Models;

namespace EventOrganisationWebAPIapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ListProductsController : ControllerBase
    {
        private readonly EventTasksContext _context;

        public ListProductsController(EventTasksContext context)
        {
            _context = context;
        }

        // GET: api/ListProducts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ListProduct>>> GetListProducts()
        {
            return await _context.ListProducts.ToListAsync();
        }

        // GET: api/ListProducts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<Product>>> GetListProduct(int id)
        {
            var products = await (from lp in _context.ListProducts
                join p in _context.Products on lp.ProductID equals p.ID
                where lp.EventTaskID == id
                select p).ToListAsync();

            return products;
        }

        // PUT: api/ListProducts/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutListProduct(int id, ListProduct listProduct)
        {
            if (id != listProduct.ID)
            {
                return BadRequest();
            }

            _context.Entry(listProduct).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ListProductExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/ListProducts
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ListProduct>> PostListProduct(ListProduct listProduct)
        {
            _context.ListProducts.Add(listProduct);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetListProduct", new { id = listProduct.ID }, listProduct);
        }

        // DELETE: api/ListProducts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteListProduct(int id)
        {
            var listProduct = await _context.ListProducts.FindAsync(id);
            if (listProduct == null)
            {
                return NotFound();
            }

            _context.ListProducts.Remove(listProduct);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ListProductExists(int id)
        {
            return _context.ListProducts.Any(e => e.ID == id);
        }
    }
}
