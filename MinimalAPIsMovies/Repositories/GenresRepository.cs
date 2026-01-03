

using Dapper;
using Microsoft.Data.SqlClient;
using MinimalAPIsMovies.Entities;

namespace MinimalAPIsMovies.Repositories
{
    public class GenresRepository : IGenresRepository
    {
        private readonly string connectionString;
        public GenresRepository(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnecion")!;
        }

        public async Task<int> Create(Genre genre)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                var query = @"INSERT INTO Genres (Name) VALUES (@Name)
                              
                              SELECT SCOPE_IDENTITY();
                              ";

                var id = await connection.QuerySingleAsync<int>(query, genre);
                genre.Id = id;
                return id;
            }
            
        }


        public async Task<List<Genre>> GetAll()
        {
            using ( var connection = new SqlConnection(connectionString))
            {
                var query1 = await connection.QueryAsync<Genre>(@"SELECT Id, Name FROM Genres");
                
                return query1.ToList();
            }
        }

        public async Task<Genre?> GetById(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                var query2 = await connection.QueryFirstOrDefaultAsync<Genre>(@"SELECT Id, Name FROM Genres WHERE Id = @Id", new {id});

                return query2;
            }
        }

        public async Task<bool> Exists(int id)
        {
            using ( var connection = new SqlConnection(connectionString))
            {
                var exists = await connection.QuerySingleAsync<bool>(@"IF EXISTS (SELECT 1 FROM genres WHERE Id = @Id)
                                                                   SELECT 1; 
                                                                ELSE
                                                                   SELECT 0;", new {id});
                return exists;
            }

        }
        public async Task Update(Genre genre)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                var exists = connection.ExecuteAsync(@"UPDATE genres SET    
                                                                Name = @Name
                                                                WHERE Id = @Id", genre);               
            }
        }
 
    }
}
 