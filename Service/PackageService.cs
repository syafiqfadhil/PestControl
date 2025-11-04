using MyPackage = PestControl.Model.Package;
using PestControl.Data;
using PestControl.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PestControl.Service
{
    public class PackageService
    {
        private readonly AppDbContext _db;
        public PackageService(AppDbContext db) => _db = db;
        public List<object> SetDropdown()
        {
            var list = _db.Packages.OrderBy(m => m.PackageName)
                .Select(m => new
                {
                    m.Id,
                    DisplayName = m.PackageId + " - " + m.PackageName
                })
                .ToList<object>();
            return list;
        }

        public MyPackage? FindById(int id)
        {
            return _db.Packages.FirstOrDefault(x => x.Id == id);
        }

        public List<MyPackage> SetGrid()
        {
            return
                _db.Packages.OrderByDescending(m => m.ModDate).ToList<MyPackage>();
        }

        public async void Update(MyPackage package)
        {
            _db.Packages.Update(package);
            await _db.SaveChangesAsync();
        }
    }
}
