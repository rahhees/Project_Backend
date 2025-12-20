using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistance.Repository
{
    public  class ProductRepository :IProductRepository
    {

        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        //get all products -AsNoTracking is used to improve performance for read only operations

        public async Task<List<Product>> GetProducts()
        {
            return await _context.Products
                .AsNoTracking().ToListAsync();
        }
        
        //get product by id 
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        }
        
        //get product by category 
        public async Task<List<Product>> GetByCategory(string category)
        {
            return await _context.Products
                .AsNoTracking().Where(p => p.Category == category).ToListAsync();
                
        }

        //get product by pagination

        public async Task<List<Product>> GetPaginatedAsync(int pageNumber,int pageSize)
        {
            return await _context.Products.AsNoTracking()
                .OrderBy(p => p.Id).Skip((pageNumber - 1) * pageSize)
                .Take(pageSize).ToListAsync();
        }

        //total pages 
        public async Task<int> GetTotalAsync()
        {
            return await _context.Products.CountAsync();
        }


        public async Task AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.Products
                .AnyAsync(p => p.Name.ToLower() == name.ToLower());
        }

        //working of the put update a specific item 
        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }
        //delete product from products list

        public async Task DeleteAsync(Product product)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
        //search product based on the query 

        public async Task<List<Product>> SearchAsync(string query)
        {
            query = query.Trim().ToLower();

            return await _context.Products
                .Where(p => p.Name.ToLower().Contains(query) || p.Category.ToLower().Contains(query)) .ToListAsync();
        }

    }
}
