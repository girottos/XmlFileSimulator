# XmlFileSimulator

A .NET 8 console application that simulates a system dropping XML media record files into a watched folder. The file is created with an exclusive lock, content is written after a delay, and the lock is released after a second delay — letting you test how another application reacts to each phase (file appears, file is written, file is free).

## Requirements

- Windows with .NET 8 Runtime installed
- Network access to the destination folder (if using a UNC path)

## Usage

```
XmlFileSimulator.exe [delayAfterCreate] [delayAfterWrite]
```

| Argument | Description | Default |
|---|---|---|
| `delayAfterCreate` | Seconds the file stays empty and locked before content is written | `5` |
| `delayAfterWrite` | Seconds the file stays locked after content is written before release | `5` |

### Examples

```bash
# Run with default delays (5s + 5s)
XmlFileSimulator.exe

# Hold empty locked file for 10s, then written locked file for 30s
XmlFileSimulator.exe 10 30

# Write content immediately, then hold lock for 60s
XmlFileSimulator.exe 0 60
```

## Interactive Prompts

When the application starts it asks two questions:

**1. Media Name**
Type any alphanumeric name (e.g. `26339` or `MYMEDIA01`) and press Enter. Leaving it blank picks a random name from the built-in sample list.

The value is used in the XML as:
- `mediaName="<value>"`
- `title="<value>"`
- `filename="<value>.mxf"`
- `creationStartTime` / `creationEndTime` (host timestamp at execution time)

A summary is shown before the file is created so you can verify the values.

**2. Output Folder**
Type a local path (e.g. `C:\Drop`) or a UNC path (e.g. `\\server\share\drop`). Leaving it blank writes to the current directory. The OS must already have read/write access to that location.

## Output File

Files are named: `<mediaName>_<yyyyMMddHHmmss>.xml`

**Example:** `26339_20260618143512.xml`

The timestamp ensures repeated runs with the same media name never overwrite a previous file.

## File Lifecycle

What the tested application will observe:

| Phase | State | Duration |
|---|---|---|
| 1 | File created, empty, exclusively locked | `delayAfterCreate` seconds |
| 2 | Content written, still exclusively locked | `delayAfterWrite` seconds |
| 3 | Lock released, file fully accessible | — |

## XML Structure

```xml
<mediaRecords>
  <media mediaName="26339" mediaType="Video" title="26339" origSOM="00:00:00;00">
    <properties>
      <classifications> ... </classifications>
    </properties>
    <mediaInstances>
      <mediaInstance mediaSetName="Nearline" filename="26339.mxf"
                     creationStartTime="2026-06-18T14:35:12"
                     creationEndTime="2026-06-18T14:35:12" ...>
        <properties>
          <audio> ... </audio>
        </properties>
      </mediaInstance>
    </mediaInstances>
  </media>
</mediaRecords>
```

## License

[MIT](LICENSE) — Copyright © 2026 Rafael Girotto
