using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Project_of_Field_Training.Models;

namespace Project_of_Field_Training.Repository
{
    public interface IAdministrationRepository
    {
        public void AddAdministration(Administration administration);
        public List<Administration> GetAll();
        public void Delete(int id);

        public Administration GetById(int id);
        public Administration GetByNational_Id(string id);
    }
}
