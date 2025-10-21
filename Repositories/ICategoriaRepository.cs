using APICatalogo.Models;
using APICatalogo.Pagination;
using X.PagedList;

namespace APICatalogo.Repositories
{
    public interface ICategoriaRepository : IRepository<Categoria>
    {
        //Task<PagedList<Categoria>> GetCategoriasAsync(CategoriasParameters categoriasParams);
        //Task<PagedList<Categoria>> GetCategoriasFiltroNomeAsync(CategoriasFiltroNome categoriasParams);  sincrono
        Task<IPagedList<Categoria>> GetCategoriasAsync(CategoriasParameters categoriasParams); 
        Task<IPagedList<Categoria>> GetCategoriasFiltroNomeAsync(CategoriasFiltroNome categoriasParams);
        
    }
}
