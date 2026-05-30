namespace User_CRUD.Models
{
    public class TableFilterViewModel
    {
        public string TableName { get; set; }

        public int CurrentPage { get; set; }
        public int PageSize { get; set; }

        public string SearchQuery { get; set; }

        public string OrderByAttribute { get; set; }
        public int OrderByAttributeIndex { get; set; }
        public bool OrderByDescending { get; set; }

        public string BaseAction { get; set; }

        public int TotalEntities { get; set; }

    }
}