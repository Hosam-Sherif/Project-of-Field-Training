using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Project_of_Field_Training.Models;

namespace Project_of_Field_Training.Repository
{
    public class AdministrationRepository: IAdministrationRepository
    {
        AppDbContext context;
        public AdministrationRepository(AppDbContext _context)
        {
            context = _context;
        }
        public List<Administration> GetAll()
        {
            return context.administrations.ToList();
        }
        public Administration GetByNational_Id(string National_Id)
        {
            return context.administrations.FirstOrDefault(a => a.UserName == National_Id);
        }
        public Administration GetById(int id)
        {
            return context.administrations.FirstOrDefault(a => a.Id == id);
        }
        public void AddAdministration(Administration administration)
        {
            context.administrations.Add(administration);
            context.SaveChanges();
        }
        public void Delete(int id)
        {
            Administration? admin = context.administrations.FirstOrDefault(x => x.Id == id);
            context.administrations.Remove(admin);
            context.SaveChanges();
        }
    }
}
