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
    public class TravelVoucherService
    {
        private readonly AppDbContext _context;

        public TravelVoucherService(AppDbContext context)
        {
            _context = context;
        }

        // Отримати всі путівки (разом з напрямом)
        public List<TravelVouchers> GetAll()
        {
            return _context.TravelVouchers
                .Include(v => v.Destination)
                .ToList();
        }

        // Отримати путівку за Id
        public TravelVouchers GetById(int id)
        {
            return _context.TravelVouchers
                .Include(v => v.Destination)
                .FirstOrDefault(v => v.Id == id);
        }

        // Додати путівку
        public void Add(TravelVouchers voucher)
        {
            _context.TravelVouchers.Add(voucher);
            _context.SaveChanges();
        }

        // Редагувати путівку
        public void Update(TravelVouchers voucher)
        {
            // Знайди існуючий запис в БД
            var existing = _context.TravelVouchers
                .FirstOrDefault(v => v.Id == voucher.Id);

            if (existing != null)
            {
                // Оновлюй поля вручну — без Update()
                existing.DestinationId = voucher.DestinationId;
                existing.Description = voucher.Description;
                existing.Price = voucher.Price;
                existing.DepartureDate = voucher.DepartureDate;
                existing.DurationDays = voucher.DurationDays;

                _context.SaveChanges();
            }
        }

        // Видалити путівку
        public void Delete(int id)
        {
            var voucher = _context.TravelVouchers.Find(id);
            if (voucher != null)
            {
                _context.TravelVouchers.Remove(voucher);
                _context.SaveChanges();
            }
        }

        // --- Аналітичні методи для окремого вікна ---

        // Найдешевші путівки
        public List<TravelVouchers> GetCheapest(int count = 5)
        {
            return _context.TravelVouchers
                .Include(v => v.Destination)
                .OrderBy(v => v.Price)
                .Take(count)
                .ToList();
        }

        // Путівки з найближчою датою відправлення
        public List<TravelVouchers> GetSoonest(int count = 5)
        {
            return _context.TravelVouchers
                .Include(v => v.Destination)
                .Where(v => v.DepartureDate >= DateTime.Today)
                .OrderBy(v => v.DepartureDate)
                .Take(count)
                .ToList();
        }
    }
}
