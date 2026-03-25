using DataAccessLayer.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repository
{
public class MemberRepository : IRepository<Member>
{
public void Add(Member entity)
{
using var db = new AppDbContext();
db.Members.Add(entity);
db.SaveChanges();
}

public Member? GetById(int id)
{
using var db = new AppDbContext();
return db.Members.AsNoTracking().FirstOrDefault(m => m.Id == id);
}

public List<Member> GetAll()
{
using var db = new AppDbContext();
return db.Members.AsNoTracking().ToList();
}

public void Update(Member entity)
{
using var db = new AppDbContext();
db.Members.Update(entity);
db.SaveChanges();
}

public void Delete(int id)
{
using var db = new AppDbContext();
var member = db.Members.Find(id);
if (member != null)
{
db.Members.Remove(member);
db.SaveChanges();
}
}

public List<Member> Search(string keyword)
{
keyword ??= "";
keyword = keyword.Trim().ToLower();

using var db = new AppDbContext();
return db.Members.AsNoTracking()
.Where(m => (m.FullName ?? "").ToLower().Contains(keyword) ||
(m.Email ?? "").ToLower().Contains(keyword))
.ToList();
}
}
}
