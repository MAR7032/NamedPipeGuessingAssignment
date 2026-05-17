using System.IO.Pipes;
using System.Text;

string agentName = args[0];

Console.WriteLine($"Agent {agentName} started");

// Connect to pipe
using NamedPipeClientStream pipeClient =
    new NamedPipeClientStream(".", "GuessPipe", PipeDirection.InOut);

pipeClient.Connect();

Console.WriteLine($"Agent {agentName} connected");

// Receive number from Master
byte[] buffer = new byte[1024];

int bytesRead = pipeClient.Read(buffer, 0, buffer.Length);

string receivedText = Encoding.UTF8.GetString(buffer, 0, bytesRead);

int targetNumber = int.Parse(receivedText);

Console.WriteLine($"Agent {agentName} received target number");

// Guessing loop
Random random = new Random();

int guess = 0;

while (guess != targetNumber)
{
    guess = random.Next(1, 1001);
}

// Send result to Master
string result =
    $"Agent {agentName} guessed the number {targetNumber}";

byte[] resultBytes = Encoding.UTF8.GetBytes(result);

pipeClient.Write(resultBytes, 0, resultBytes.Length);

Console.WriteLine(result);

Console.ReadLine();