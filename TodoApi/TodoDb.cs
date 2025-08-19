using Microsoft.EntityFrameworkCore;

namespace TodoApi.TodoApi
{
    public class TodoDb : DbContext
    {
        public TodoDb(DbContextOptions<TodoDb> options): base  (options) { }

        public DbSet<Todo> Todos => Set<Todo>();
    } 
}
