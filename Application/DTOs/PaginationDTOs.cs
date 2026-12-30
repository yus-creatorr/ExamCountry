namespace Application.DTOs;

public class PaginationDTOs
{
    private int pageNumber = 1;
    private int pageSize = 10;

    public int PageNumber
    {
        get => pageNumber;
        set => pageNumber = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => pageSize;
        set => pageSize = value < 1 || value > 100 ? 10 : value;
    }
}
