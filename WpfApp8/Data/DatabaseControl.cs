using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using PhoneDataGridApp.Models;

namespace PhoneDataGridApp.Data
{
    public static class DatabaseControl
    {
        public static List<Phone> GetPhonesForView()
        {
            using (var ctx = new DbAppContext())
            {
                return ctx.Телефон
                    .Include(p => p.Company)
                    .OrderBy(p => p.Title)
                    .ToList();
            }
        }

        public static List<Company> GetCompanies()
        {
            using (var ctx = new DbAppContext())
            {
                return ctx.Компания
                    .OrderBy(c => c.Title)
                    .ToList();
            }
        }

        public static void AddPhone(Phone phone)
        {
            using (var ctx = new DbAppContext())
            {
                ctx.Телефон.Add(phone);
                ctx.SaveChanges();
            }
        }

        public static void UpdatePhone(Phone phone)
        {
            using (var ctx = new DbAppContext())
            {
                var existingPhone = ctx.Телефон.FirstOrDefault(p => p.Id == phone.Id);

                if (existingPhone == null)
                {
                    throw new ArgumentException("Телефон не найден");
                }

                existingPhone.Title = phone.Title;
                existingPhone.CompanyId = phone.CompanyId;
                existingPhone.Price = phone.Price;
                existingPhone.Description = phone.Description;
                existingPhone.ImagePath = phone.ImagePath;

                ctx.SaveChanges();
            }
        }

        public static void DeletePhone(int id)
        {
            using (var ctx = new DbAppContext())
            {
                var phone = ctx.Телефон.Find(id);
                if (phone != null)
                {
                    ctx.Телефон.Remove(phone);
                    ctx.SaveChanges();
                }
            }
        }

        public static Phone GetPhoneById(int id)
        {
            using (var ctx = new DbAppContext())
            {
                return ctx.Телефон
                    .Include(p => p.Company)
                    .FirstOrDefault(p => p.Id == id);
            }
        }
    }
}
