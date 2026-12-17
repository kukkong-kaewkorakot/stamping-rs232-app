# StampingApp (Stamp Machine Comm)

A Windows desktop application for automotive manufacturing. It sends stamping data from a text file to a stamping machine over RS-232. The machine asks for data, the app sends one record, and the app moves to the next record when the machine confirms it.

**Built with:** C#, .NET Framework 4.8, Windows Forms, RS-232 serial communication

## Highlights

- A request and response protocol with `STX`/`ETX` framing and ENQ, ACK and NAK handling
- Connection monitoring using the serial port's CD and DSR signals, with automatic reconnection
- Safeguards for production use: record length checks, password and confirmation before sending, and a stop after 3 rejections
- Separate system and user logs for traceability

## Features

- Loads a list of records from a `.txt` file
- Starts from any sequence number the operator enters
- Sends records automatically in response to the machine's requests
- Shows the last sent record, the next record and the last 8 requests received
- Reconnects to the serial port automatically and shows **Connection Normal** / **Connection NG**
- Asks for a password before sending starts
- Lets you change serial port settings in the app
- Writes a system log and a user log when the app closes

## Requirements

| Item | Needed |
|---|---|
| OS | Windows |
| Runtime | .NET Framework 4.8 |
| IDE | Visual Studio 2022 |
| Installer project | Visual Studio extension *Microsoft Visual Studio Installer Projects* |
| Hardware | An RS-232 port (or USB-to-serial adapter) connected to the stamping machine |

## Build and run

1. Clone the repository.
2. Open `TemporarySystem_v1.sln` in Visual Studio.
3. Restore NuGet packages (right-click the solution, then **Restore NuGet Packages**).
4. Set `TemporarySystem_v1` as the startup project and press **F5**.

To make an installer, build the `Stamping Setup` project. It installs to `C:\Program Files\TemSys`.

## How to use

1. **Set up the connection.** Click **Commu.**, click **Ports** to load the current settings, adjust them and click **Confirm**.
2. **Wait for Connection Normal.** The app checks the port every 4 seconds. It reports a normal connection only when the port is open and the CD or DSR signal from the machine is on.
3. **Choose the data file.** Click **Refer** and select the `.txt` file.
4. **Enter the start sequence number** (the first 4 characters of the record to start from).
5. Click **Start Sending**, enter the password and confirm.
6. The app now answers the machine's requests until all records are sent. Click **Stop Sending** to stop early.

The **ENQ** and **ACK** buttons simulate the matching request from the machine, for manual operation or testing.

## Data file format

One record per line. Each record must be **exactly 29 characters** after any surrounding double quotes are removed.

| Position (1-based) | Length | Field |
|---|---|---|
| 1–4 | 4 | Sequence number |
| 5–21 | 17 | Frame number |
| 22 | 1 | VIN condition |
| 23–25 | 3 | Frame part code |
| 26 | 1 | Stamp status |
| 27–28 | 2 | Line code |
| 29 | 1 | Stamp type |

Only `.txt` files work. The code has an Excel reader, but it is unfinished.

## Communication protocol

Messages in both directions are framed with `STX` (`0x02`) and `ETX` (`0x03`).

**Machine to app**

| Bytes between STX and ETX | Meaning | What the app does |
|---|---|---|
| `05 05 05` | ENQ (request data) | Sends the current record |
| `06` | ACK (accepted) | Moves to the next record, if an ENQ came before it |
| `15` | NAK (rejected) | Sends the same record again, if an ENQ came before it |

**App to machine:** `STX` + the 29-character record (ASCII) + `ETX`

Sending stops when all records are sent or after 3 NAKs in a row.

## Configuration

Default settings are in `TemporarySystem_v1/App.config`.

| Key | Default | Values |
|---|---|---|
| `PortName` | `COM3` | Serial port name |
| `BaudRate` | `9600` | |
| `DataBits` | `8` | `7` or `8` |
| `StopBits` | `1` | `1` = one, `2` = two, `3` = 1.5 (`0` = none is not supported by .NET) |
| `Parity` | `0` | `0` none, `1` odd, `2` even, `3` mark, `4` space |
| `Handshake` | `0` | `0` none, `1` XOn/XOff, `2` RTS, `3` RTS + XOn/XOff |
| `ReceiveBytes` | `1` | Number of received bytes that triggers a read |
| `RTS`, `DTR` | `true` | `true` or `false` |
| `Password` | see file | Password required to start sending |

**Change the default password before real use.** It is stored as plain text. To change it in the app, open the password prompt and double-click the **Password** label.

## Logs

When the app closes it writes two files to `C:\Program Files\TemSys\Log\`:

- `dd-MM-yyyy_N_SYS.txt`: all events (start, stop, ENQ, ACK, NAK, data sent)
- `dd-MM-yyyy_N_USER.txt`: records completed successfully

The `Log` folder must already exist and be writable by the user. The app does not create it, and `Program Files` normally needs administrator rights. Logs are kept in memory until the app closes, so they are lost if the app crashes.

## Project structure

```
StampingApp/
├── TemporarySystem_v1.sln
├── Stamping Setup/              Installer project
└── TemporarySystem_v1/
    ├── Program.cs               Entry point
    ├── Main.cs                  Main screen and sending logic
    ├── ComPortFunction.cs       Serial port handling and protocol
    ├── ReadFunction.cs          Data file reading
    ├── DataFunction.cs          Record search and validation
    ├── ConfigForm.cs            Serial settings screen
    ├── PasswordForm.cs          Password prompt
    ├── ChangePasswordForm.cs    Change password screen
    ├── PasswordFunction.cs      Password checks
    ├── AppSettingFunction.cs    Reads and writes App.config settings
    └── App.config               Default settings
```

## Troubleshooting

| Problem | Check |
|---|---|
| **Connection NG** | Port name in **Commu.**, cable, and that no other program is using the port. The machine must raise CD or DSR. |
| `Stamp Machine cant't be confirm -DR off` | The connection dropped while sending. Reconnect, then start again from the correct sequence number. |
| `Abnormal data digit in data files on Line N` | Line N is not 29 characters long. |
| Error saving log on close | The log folder is missing or not writable. |
