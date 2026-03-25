using DataAccessLayer.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository
{
public class CategoryRepository : IRepository<Category>
{
public void Add(Category entity)
{
using var db = new AppDbContext();
db.Categories.Add(entity);
db.SaveChanges();
}

public Category? GetById(int id)
{
using var db = new AppDbContext();
return db.Categories.AsNoTracking().FirstOrDefault(c => c.Id == id);
}

public List<Category> GetAll()
{
using var db = new AppDbContext();
return db.Categories.AsNoTracking().ToList();
}

public void Update(Category entity)
{
using var db = new AppDbContext();
db.Categories.Update(entity);
db.SaveChanges();
}

public void Delete(int id)
{
using var db = new AppDbContext();
var category = db.Categories.Find(id);
if (category != null)
{
db.Categories.Remove(category);
db.SaveChanges();
}
}

public List<Category> Search(string keyword)
{
keyword ??= "";
keyword = keyword.Trim().ToLower();

using var db = new AppDbContext();
return db.Categories.AsNoTracking()
.Where(c => (c.Name ?? "").ToLower().Contains(keyword))
.ToList();
}
}
}
