using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

using Godot;

public partial class EngineHandler : Node2D {
	public string enginePath = "";
	public List<string> moves;

	private Process engineProcess;
	private StreamWriter engineInput;

	public override void _Ready() {
		moves = new List<string>();
		StartRead();
	}

	public void AddMove(string move) {
		moves.Add(move);
	}

	private void StartRead() {
		var engineRunInfo = new ProcessStartInfo {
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
		engineProcess = new Process { StartInfo = engineRunInfo };
		engineProcess.OutputDataReceived += ReceivedEngineOutput;
		engineProcess.ErrorDataReceived += (sender, e) => {
			if (e.Data != null) GD.PrintErr($"Error: {e.Data}");
		};

		// start engine
		engineProcess.Start();
		engineInput = engineProcess.StandardInput;
		engineProcess.BeginOutputReadLine(); // connects signal
		engineProcess.BeginErrorReadLine(); // connects signal

		SendCommand("uci");
	}

	private void ReceivedEngineOutput(object sender, DataReceivedEventArgs e) {
		if (string.IsNullOrEmpty(e.Data)) return;
		string receivedData = e.Data.Trim();
		CallDeferred(MethodName.ProcessEngineOutput, receivedData);
	}

	private void ProcessEngineOutput(string data) {
		GD.Print("received from engine: " + data);

		string[] parts = data.Split(" ");
		switch (parts[0]) {
			case "uciok":
				SendCommand("isready");
				break;
			case "readyok":
				SendCommand("position startpos moves " + moves);
				break;
			case "bestmove":
				moves.Add(parts[1]);
				break;
		}
	}

	public void SendCommand(string command) {
		if (engineProcess != null && engineInput != null && !engineProcess.HasExited) {
			Console.WriteLine(command);
		}
	}

	public override void _ExitTree() {
		if (engineProcess != null && !engineProcess.HasExited) {
			try {
				SendCommand("quit");
				engineProcess.WaitForExit(500);
			}
			finally {
				engineProcess.Kill();
				engineProcess.Dispose();
			}
		}
	}
}
