namespace _1509.Models
{
    public class QueryOptions
    {
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string OrderPropertyName { get; set; } = string.Empty;
        public string SearchPropertyName { get; set; } = "Title";
        public string SearchTerm { get; set; } = string.Empty;

        public string OrderName => OrderPropertyName switch
        {
            "Name" => "Название",
            "TotalViews" => "Просмотры",
            "CreatedAt" => "Дата публикации",
            _ => "Не выбрано"
        };

        public bool DescendingOrder { get; set; }
    }
}
