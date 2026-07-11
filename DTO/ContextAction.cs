interface IMyActions
{
    public List<Guid> IdsLikes { get; set; }
    public event Action<List<Guid>>? GetIdsLikes;
    void Notify(List<Guid> idsLikes);
}

    public class MyActions : IMyActions
{
    public event Action<List<Guid>>? GetIdsLikes;
    // public Guid userToken { get; set; }
    public List<Guid> IdsLikes { get; set; }

        public void Notify(List<Guid> idsLikes)
    {
        GetIdsLikes?.Invoke(IdsLikes);
    }
}