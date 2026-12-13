using MyBlazorServerApp;

namespace MyApp.IntegrationTests;

public static class PostTestData
{
    public static Post CreatePost(Guid userId) =>
        new("Тестовый пост", userId, true, "Тестовый заголовок");
}
