namespace User_CRUD.Models
{
    public class TableViewModel<T>
    {
        public List<T> Entity { get; set; }
        public TableFilterViewModel TableFilterViewModel { get; set; }

        public int TotalPages =>
            TableFilterViewModel.PageSize == 0
            ? 1
            : (int)Math.Ceiling(
                (double)TableFilterViewModel.TotalEntities /
                TableFilterViewModel.PageSize);
    }
}