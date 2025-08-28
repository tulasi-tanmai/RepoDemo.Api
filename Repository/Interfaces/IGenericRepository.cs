//The Objective of creating a repository is to provide a centralized location for 
//data access logic, promoting separation of concerns and making the application easier to maintain and test.

// using System.Linq.Expressions;
// namespace RepoDemo.Api.Repository.Interfaces
// {
//     public interface IGenericRepository<T> where T : class
//         //we are calling with this class as IgenericRepository 
//     {
//         Task<IEnumerable<T>> GetAllAsync();
//         //Get all the records from the database

//         Task<T> GetByIdAsync(int id);
        
//         Task<T?>

        
//     }
// }

//The Objective of creating a repository is to provide a centralized location for data access logic, promoting separation of concerns and making the application easier to maintain and test.

using System.Linq.Expressions;

namespace RepoDemo.Api.Repository.Interfaces
{
    public interface IGenericRepository<T> where T : class
        // WE ARE CALLING THIS CLASS AS IGenericRepository as it is a generic interface for all repositories
        // we can refer this class as metadata as it contains only method signatures which we will be using further
    {
        Task<IEnumerable<T>> GetAllAsync();//AT RUN TIME <T> WILL BE REPLACED WITH THE ACTUAL ENTITY TYPE
        
        // THIS METHOD WILL HELP US TO RETRIEVE A SINGLE ENTITY BY ITS ID
        Task<T?> GetByIdAsync(int id);
        // THIS METHOD WILL HELP US TO ADD A NEW ENTITY IN ASYNC MANNER
        Task AddAsync(T entity);
        // THIS METHOD WILL HELP US TO UPDATE AN EXISTING ENTITY IN ASYNC MANNER
        Task UpdateAsync(T entity);
        // this method will help us in deleting an entity which is existed
        Task DeleteAsync(int id);
        // this method will help us in deleting an entity by its ID
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    }
}

//All the methods that are defined in this interface will help us in performing CRUD operations on the entities.//
//Here entities refer to the objects that are being managed by the application, such as products, orders, customers, etc.