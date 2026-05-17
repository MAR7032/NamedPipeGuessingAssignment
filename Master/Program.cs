using System.Diagnostics;
using System.IO.Pipes;
using System.Text;

Console.WriteLine("Master started");

Random random = new Random();
int targetNumber = random.Next(1, 1001);

Console.WriteLine($"Target number: {targetNumber}");

string agentPath = @"..\..\..\..\Agent\bin\Debug\net10.0\Agent.exe";

// Start Agents
Process agent1 = new Process();
agent1.StartInfo.FileName = agentPath;
agent1.StartInfo.Arguments = "First";
agent1.Start();

Process agent2 = new Process();
agent2.StartInfo.FileName = agentPath;
agent2.StartInfo.Arguments = "Second";
agent2.Start();

Console.WriteLine("Agents started");

// Create tasks for both agents
Task<string> task1 = HandleAgentAsync("First", targetNumber);
Task<string> task2 = HandleAgentAsync("Second", targetNumber);

// Wait for the first agent to finish
Task<string> winnerTask = await Task.WhenAny(task1, task2);

string winnerResult = await winnerTask;

Console.WriteLine();

string winnerName = "Unknown";

if (winnerResult.Contains("Agent First"))
{
    winnerName = "First";
}
else if (winnerResult.Contains("Agent Second"))
{
    winnerName = "Second";
}

Console.WriteLine($"Winner: Agent {winnerName}");
Console.WriteLine(winnerResult);

// Wait for second agent also, so we can record both times
string result1 = await task1;
string result2 = await task2;

Console.WriteLine();
Console.WriteLine("All results:");
Console.WriteLine(result1);
Console.WriteLine(result2);

Console.ReadLine();

static async Task<string> HandleAgentAsync(string agentName, int targetNumber)
{
    using NamedPipeServerStream pipeServer =
        new NamedPipeServerStream("GuessPipe", PipeDirection.InOut, 2);

    Console.WriteLine($"Waiting for Agent {agentName}...");

    await pipeServer.WaitForConnectionAsync();

    Console.WriteLine($"Agent {agentName} connected");

    Stopwatch stopwatch = Stopwatch.StartNew();

    byte[] numberBytes = Encoding.UTF8.GetBytes(targetNumber.ToString());

    await pipeServer.WriteAsync(numberBytes, 0, numberBytes.Length);
    await pipeServer.FlushAsync();

    byte[] buffer = new byte[1024];

    int bytesRead = await pipeServer.ReadAsync(buffer, 0, buffer.Length);

    stopwatch.Stop();

    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

    return $"{message} | Time: {stopwatch.ElapsedMilliseconds} ms";
}