using DemoSession3.DataAccess.Models.Departments;
using DemoSession3.DataAccess.Repositories.Generics;

namespace DemoSession3.DataAccess.Repositories.Departments
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {
     
    }
}