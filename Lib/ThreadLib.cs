using OpenAI;
using OpenAI.Threads;

namespace Lib;

public class ThreadLib : IThreadLib
{
    public async Task<ThreadResponse> CreateThread(CancellationToken cancellationToken = default)
    {
        const string apiKey = "redacted";
        const string organizationId = "redacted";
        const string projectId = "redacted"; 

        var openAIClient = new OpenAIClient(new OpenAIAuthentication(apiKey, organizationId, projectId));
        var thread = await openAIClient.ThreadsEndpoint.CreateThreadAsync(
            new CreateThreadRequest([new Message(content: "1+2=?", role: Role.User)]), cancellationToken: cancellationToken
        );

        return thread;
    }   
}

public interface IThreadLib
{
    Task<ThreadResponse> CreateThread(CancellationToken cancellationToken = default);
}