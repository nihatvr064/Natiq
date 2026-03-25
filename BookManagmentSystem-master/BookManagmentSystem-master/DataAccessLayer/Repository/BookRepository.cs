using DataAccessLayer.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository
{
public class BookRepository : IRepository<Book>
{
public void Add(Book entity)
{
using var db = new AppDbContext();
db.Books.Add(entity);
db.SaveChanges();
}

public Book? GetById(int id)
{
using var db = new AppDbContext();
return db.Books.AsNoTracking().FirstOrDefault(b => b.Id == id);
}

public List<Book> GetAll()
{
using var db = new AppDbContext();
return db.Books.AsNoTracking().ToList();
}

public void Update(Book entity)
{
using var db = new AppDbContext();
db.Books.Update(entity);
db.SaveChanges();
}

public void Delete(int id)
{
using var db = new AppDbContext();
var book = db.Books.Find(id);
if (book != null)
{
db.Books.Remove(book);
db.SaveChanges();
}
}

public List<Book> Search(string keyword)
{
keyword ??= "";
keyword = keyword.Trim().ToLower();

using var db = new AppDbContext();
return db.Books.AsNoTracking()
.Where(b => (b.Title ?? "").ToLower().Contains(keyword) ||
(b.Author ?? "").ToLower().Contains(keyword) ||
(b.ISBN ?? "").ToLower().Contains(keyword))
.ToList();
}
}
}
