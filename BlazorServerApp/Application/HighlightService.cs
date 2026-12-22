using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components;
using System.Text.Encodings.Web;
using System.Text;
public interface IHighlightService
{
    Task DeleteHighlights(Guid authorOfPost, Guid user, Guid postid);
    Task DeleteMyHighlights(Guid user, Guid postid);
    Task Add(Guid postId, int startIndex, int length, Guid userId, Guid authorOfPost);
    Task<List<ViewPostDto>> Get(ILookup<Guid, Highlight> highlightsLookup, List<ViewPostDto> viewPostDtos, Guid userid);

}
public class HighlightService : IHighlightService
{
    private readonly ILogger<HighlightService> _logger;
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
    private readonly ICurrentUserService _currentUserService;
    public HighlightService(ILogger<HighlightService> logger, IDbContextFactory<ApplicationDbContext> dbContextFactory, ICurrentUserService currentUserService)
    {
        _logger = logger;
        this.dbContextFactory = dbContextFactory;
        _currentUserService = currentUserService;
    }
    public async Task DeleteMyHighlights(Guid user, Guid postid)
    {
        var currentUserId = await _currentUserService.GetUserIdAsync();
        if (currentUserId is null)
            throw new UnauthorizedAccessException("An authenticated user is required.");

        var dbContext = dbContextFactory.CreateDbContext();
        await dbContext.Highlights
           .Where(h => h.PostId == postid && h.UserId == currentUserId.Value)
           .ExecuteDeleteAsync();
    }
    public async Task DeleteHighlights(Guid authorOfPost, Guid user, Guid postid)
    {
        var currentUserId = await _currentUserService.GetUserIdAsync();
        if (currentUserId is null)
            throw new UnauthorizedAccessException("An authenticated user is required.");

        if (authorOfPost != currentUserId.Value)
            return;
        var dbContext = dbContextFactory.CreateDbContext();
        await dbContext.Highlights
           .Where(h => h.PostId == postid && h.UserId == currentUserId.Value)
           .ExecuteDeleteAsync();

    }
    public async Task Add(Guid postId, int startIndex, int length, Guid userId, Guid authorOfPost)
    {
        var currentUserId = await _currentUserService.GetUserIdAsync();
        if (currentUserId is null)
            throw new UnauthorizedAccessException("An authenticated user is required.");

        //Добавить запрет на наложения автора и читателей
        //просто вырезать кусок и все
        System.Console.WriteLine("Сервис выделений отработал");

        System.Console.WriteLine(authorOfPost.ToString());
        System.Console.WriteLine(currentUserId.Value.ToString());

        Highlight highlight = new(currentUserId.Value, postId)
        {
            StartIndex = startIndex,
            Length = length
        };
        var dbContext = dbContextFactory.CreateDbContext();
        await dbContext.Highlights.AddAsync(highlight);
        await dbContext.SaveChangesAsync();// сохраняем изменения в бд

        //сначала забираем все выделения данного пользователя в память
        var highlights = await dbContext.Highlights.Where(h => h.PostId == postId && h.UserId == currentUserId.Value).ToListAsync();
        //теперь достаем хайлайты автора чтобы вычесть их из читателских
        // var author = await dbContext.Highlights
        // .Where(a => a.PostId == postId && a.UserId == authorOfPost)
        // .Select(l => new int[] { l.StartIndex, l.StartIndex + l.Length })
        // .ToListAsync();

        // затем Удаляем все выделения пользователя для этого поста из базыa
        await dbContext.Highlights
            .Where(h => h.PostId == postId && h.UserId == currentUserId.Value)
            .ExecuteDeleteAsync();

        //теперь работаем в памяти с тем что забрали с бд
        var listH = highlights.Select(l => new int[] { l.StartIndex, l.StartIndex + l.Length }).ToList();
        //передаем компаратор в метод
        listH.Sort((a, b) => a[0].CompareTo(b[0]));
        // Слияние пересекающихся или идущих подряд интервалов
        List<int[]> merged = [listH[0]];

        foreach (var interval in listH.Skip(1))
        {
            var lastMerged = merged[^1];
            // расширяем или добавляем
            if (interval[0] <= lastMerged[1])
            {
                lastMerged[1] = Math.Max(lastMerged[1], interval[1]);
            }
            else
            {
                merged.Add(interval);
            }
        }


        List<int[]> result = new List<int[]>();

        //емть ли один элемент не пустой и длины больше 0 
        //ПРОВЕРКА
        // bool hasnoempty = author.Any(a => a != null && a.Length > 0);
        // foreach (var item in author)
        // {
        //     System.Console.WriteLine("элемент");
        //     foreach (var i in item)
        //     {
        //         System.Console.WriteLine("начало и длина");
        //         System.Console.WriteLine(i);
        //     }

        // }

        // System.Console.WriteLine(hasnoempty);


        //если автор выделял свой пост

        // if (hasnoempty)
        // {
        //     var firstlist = merged.ToArray();
        //     var secondlist = author.ToArray();

        //     int i = 0;
        //     int j = 0;
        //     while (i < firstlist.Length && j < secondlist.Length)
        //     {
        //         int one = firstlist[i][1];
        //         int two = secondlist[j][1];

        //         int min = Math.Max(firstlist[i][0], secondlist[j][0]);
        //         int max = Math.Min(firstlist[i][1], secondlist[j][1]);

        //         if (firstlist[i][0] < secondlist[j][0])
        //         {
        //             result.Add([firstlist[i][0], min]);
        //             result.Add([max, firstlist[i][1]]);
        //         }
        //         else
        //         {
        //             result.Add([secondlist[j][0], min]);
        //             result.Add([max, secondlist[j][1]]);
        //         }

        //         if (one < two) i++;
        //         else j++;
        //     }
        // }else
        result = merged;
        // создание обновленного списка Highlight  
        List<Highlight> highlightsToInsert = result.Select(m => new Highlight(currentUserId.Value, postId)
        {
            StartIndex = m[0],
            Length = m[1] - m[0]
        }).ToList();


        await dbContext.Highlights.AddRangeAsync(highlightsToInsert);
        await dbContext.SaveChangesAsync();// сохраняем обновленный список
    }
    public async Task<List<ViewPostDto>> Get(ILookup<Guid, Highlight> highlights, List<ViewPostDto> posts, Guid userid)
    {

        // обернуть наверное все это поскольку ошибка может быть только в крайних случаях
        foreach (var post in posts)
        {
            if (string.IsNullOrEmpty(post.Text))
                continue;

            // Получаем интервалы
            var merged = highlights[post.PostId]
            //    .Select(l => new int[] { l.StartIndex, l.StartIndex + l.Length })
                .ToList();
            merged.Sort((a, b) => a.StartIndex.CompareTo(b.StartIndex));
            var author = highlights[post.PostId].Where(a => a.UserId == post.UserId).Select(a => a.UserId).FirstOrDefault();

            var sb = new StringBuilder();
            int currentIndex = 0;

            string yellow = "<mark style=\"background-color:  #fff568; color: #555555;\">";
            string red = "<mark style=\"background-color: red; color: #555555;\">";
            foreach (var highlight in merged)
            {
                int start = highlight.StartIndex;
                int end = highlight.Length + start;

                // Защита от выхода за границы строки
                if (start > post.Text.Length) break;
                if (end > post.Text.Length) end = post.Text.Length;

                System.Console.WriteLine("автор выделения" + highlight.UserId);
                // if (highlight.UserId == author)
                // {
                //     if (start > currentIndex)
                //     {
                //         sb.Append(post.Text.Substring(currentIndex, start - currentIndex));
                //     }
                //     string highlightedText = post.Text.Substring(start, end - start);
                //     sb.Append(yellow);
                //     sb.Append(highlightedText);
                //     _logger.LogWarning($"вы выделили: {highlightedText}");
                //     sb.Append("</mark>");
                //     currentIndex = end;
                // }
                // else
                {
                    if (start > currentIndex)
                    {
                        sb.Append(post.Text.Substring(currentIndex, start - currentIndex));
                    }
                    string highlightT = post.Text.Substring(start, end - start);
                    sb.Append(yellow);
                    sb.Append(highlightT);
                    _logger.LogWarning($"проблемное выделение: {highlightT}");
                    sb.Append("</mark>");

                    currentIndex = end;
                }
            }
            if (currentIndex < post.Text.Length)
            {
                sb.Append(post.Text.Substring(currentIndex));
            }

            post.MarkupText = (MarkupString)sb.ToString();

            // Console.WriteLine($"Выделение успешно сформировано для поста {post.PostId}");
        }

        return posts;
    }


}
