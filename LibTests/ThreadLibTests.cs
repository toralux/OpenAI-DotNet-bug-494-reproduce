namespace LibTests;

public class ThreadLibTests
{
    [Fact]
    public async Task ThreadLibTests_CreateThread_ExpectSuccess()
    {
        var threadLib = new Lib.ThreadLib();
        var cancellationToken = new CancellationTokenSource().Token;
        var threadResponse = await threadLib.CreateThread(cancellationToken);

        Assert.NotNull(threadResponse);
    }
}