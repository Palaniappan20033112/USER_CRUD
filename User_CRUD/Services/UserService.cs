using User_CRUD.Models;
using System.Linq;
using System;

public class UserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public TableViewModel<User> GetUserTable(
        int page = 1,
        int pageSize = 8,
        string searchQuery = "",
        string orderByAttribute = "",
        bool orderByDescending = false,
        int orderByAttributeIndex = 0)
    {
        var query = _context.Users.AsQueryable();

        // CLEAN SEARCH: Removed redundant .ToLower() and null-coalescing loops
        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            var q = searchQuery.Trim();
            query = query.Where(u => u.Name.Contains(q) ||
                                     u.Email.Contains(q) ||
                                     u.Phone.Contains(q));
        }

        // DEFAULT SORT
        if (string.IsNullOrEmpty(orderByAttribute))
        {
            orderByAttribute = nameof(User.Name);
            orderByDescending = false;
        }

        // EXTENDED SORTING: Added all visible grid columns properly
        query = orderByAttribute switch
        {
            nameof(User.Email) => orderByDescending ? query.OrderByDescending(x => x.Email) : query.OrderBy(x => x.Email),
            nameof(User.Phone) => orderByDescending ? query.OrderByDescending(x => x.Phone) : query.OrderBy(x => x.Phone),
            nameof(User.Address) => orderByDescending ? query.OrderByDescending(x => x.Address) : query.OrderBy(x => x.Address),
            nameof(User.Gender) => orderByDescending ? query.OrderByDescending(x => x.Gender) : query.OrderBy(x => x.Gender),
            _ => orderByDescending ? query.OrderByDescending(x => x.Name) : query.OrderBy(x => x.Name)
        };

        var totalEntities = query.Count();

        var paged = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new TableViewModel<User>
        {
            Entity = paged,
            TableFilterViewModel = new TableFilterViewModel
            {
                TableName = "User List",
                CurrentPage = page,
                PageSize = pageSize,
                SearchQuery = searchQuery ?? "",
                OrderByAttribute = orderByAttribute,
                OrderByAttributeIndex = orderByAttributeIndex,
                OrderByDescending = orderByDescending,
                TotalEntities = totalEntities
            }
        };
    }

    public User GetById(int id) => _context.Users.FirstOrDefault(x => x.Id == id);

    public void Create(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var user = _context.Users.FirstOrDefault(x => x.Id == id);
        if (user != null)
        {
            _context.Users.Remove(user);
            _context.SaveChanges();
        }
    }
}