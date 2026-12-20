public static class GenerateMessageItem
{
    public static TheoryData<Guid, Guid, string, long> GetTestGuid() => new()
    {
        // {Guid.NewGuid(), Guid.NewGuid(), "",                    123}, //пустой меес
        {Guid.NewGuid(), Guid.NewGuid(), new string('a', 210), 123}, //
        // {Guid.Empty, Guid.NewGuid(), new string('a', 210), 123}, // еслои юзера нет
        

    };
}