using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Travel_company.Data;
using Travel_company.Models;
using Microsoft.EntityFrameworkCore;

namespace Travel_company.Services
{
    public class DestinationService
    {   
        private readonly AppDbContext _context;

        public DestinationService(AppDbContext context)
        {
            _context = context;
        }

        // Отримати всі напрями
        public List<Destinations> GetAll()
        {
            return _context.Destinations.ToList();
        }

        // Отримати напрям за Id
        public Destinations GetById(int id)
        {
            return _context.Destinations.FirstOrDefault(d => d.Id == id);
        }

        // Додати новий напрям
        public void Add(Destinations destination)
        {
            _context.Destinations.Add(destination);
            _context.SaveChanges();
        }

        // Редагувати напрям
        public void Update(Destinations destination)
        {
            _context.Destinations.Update(destination);
            _context.SaveChanges();
        }

        // Видалити напрям
        public void Delete(int id)
        {
            var destination = _context.Destinations.Find(id);
            if (destination != null)
            {
                _context.Destinations.Remove(destination);
                _context.SaveChanges();
            }
        }

        // Напрями, де найбільше путівок
        public List<string> GetMostPopularDestinations()
        {
            return _context.TravelVouchers
                .Include(v => v.Destination)   
                .GroupBy(v => v.Destination.Name)
                .OrderByDescending(g => g.Count())
                .Select(g => $"{g.Key}: {g.Count()} путівок")
                .Take(5)
                .ToList();
        }

        // Напрями з найдорожчою середньою ціною
        public List<string> GetMostExpensiveDestinations()
        {
            return _context.TravelVouchers
                .Include(v => v.Destination)   
                .GroupBy(v => v.Destination.Name)
                .OrderByDescending(g => g.Average(v => v.Price))
                .Select(g => $"{g.Key}: {g.Average(v => v.Price):C}")
                .Take(5)
                .ToList();
        }
    }
}
