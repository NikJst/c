interface IPostState
{
    public event Action<ViewPostDto>? PostCreated;
    void Notify(ViewPostDto post);
}
public class PostState : IPostState
{
    public event Action<ViewPostDto>? PostCreated;

    public void Notify(ViewPostDto post)
    {
        PostCreated?.Invoke(post);
    }
}