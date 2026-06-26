using System;
using System.Diagnostics;
using System.IO;

using Godot;


public partial class EngineHandler : Node2D
{
	public string enginePath = "";

	private Process engineProcess;
	private StreamWriter engineInput;

	public override void _Ready()
	{
		StartRead();
	}

	private void StartRead()
	{
		var engineRunInfo = new ProcessStartInfo
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardError = true,
			RedirectStandardInput = true,
			RedirectStandardOutput = true,
			FileName = enginePath
		};

		// setup the process
		// redicrect the command-line output to the functions
		// also handles errors thrown
		engineProcess = new Process{StartInfo = engineRunInfo};
		engineProcess.OutputDataReceived += ReceivedEngineOutput;
		engineProcess.ErrorDataReceived += (sender, e) =>
		{
			if (e.Data != null)	GD.PrintErr($"Error: {e.Data}");
		};

		// start engine
		engineProcess.Start();
		engineInput = engineProcess.StandardInput;
		engineProcess.BeginOutputReadLine(); // connects signal
		engineProcess.BeginErrorReadLine(); // connects signal

		BeginUCI();
	}

	private void ReceivedEngineOutput(object sender, DataReceivedEventArgs e)
	{
		string receivedData = e.Data.Trim();
	}

	private void BeginUCI()
	{
		SendCommand("uci");
	}

	public void SendCommand(string command)
	{
		if (engineProcess != null && engineInput != null && !engineProcess.HasExited)
		{
			Console.WriteLine(command);
		}
	}
}
