using System.Text;

// Optional CLI args: delayAfterCreate (seconds), delayAfterWrite (seconds)
int delayAfterCreate = args.Length > 0 && int.TryParse(args[0], out int d1) ? d1 : 5;
int delayAfterWrite  = args.Length > 1 && int.TryParse(args[1], out int d2) ? d2 : 5;

string[] sampleNames =
[
    "26339", "44221NC", "44376NC",
    "631455", "DPHDNFLSUP0913015665", "DPHDNFLSUP0913030666"
];

Console.WriteLine("==============================");
Console.WriteLine("     XML File Simulator");
Console.WriteLine("==============================");
Console.WriteLine();

// 1. Media Name input
Console.Write("Media Name (press Enter for a random sample): ");
string? nameInput = Console.ReadLine()?.Trim();

string mediaName = string.IsNullOrEmpty(nameInput)
    ? sampleNames[Random.Shared.Next(sampleNames.Length)]
    : nameInput;

// Capture timestamp once so both XML fields and filename share the same value
DateTime ts            = DateTime.Now;
string creationTime    = ts.ToString("yyyy-MM-ddTHH:mm:ss");
string fileTimestamp   = ts.ToString("yyyyMMddHHmmss");

// 2. Show resolved values to operator
Console.WriteLine();
Console.WriteLine("  ┌─────────────────────────────────────────────────");
Console.WriteLine($"  │  mediaName  : {mediaName}");
Console.WriteLine($"  │  title      : {mediaName}");
Console.WriteLine($"  │  filename   : {mediaName}.mxf");
Console.WriteLine($"  │  timestamps : {creationTime}");
Console.WriteLine("  └─────────────────────────────────────────────────");
Console.WriteLine();

// 3. Destination folder
Console.Write("Output folder (drive path or UNC, e.g. C:\\Drop or \\\\server\\share\\drop): ");
string? folderInput = Console.ReadLine()?.Trim();

string outputDir = string.IsNullOrEmpty(folderInput)
    ? Directory.GetCurrentDirectory()
    : folderInput;

// 4. Output filename: <mediaName>_<yyyyMMddHHmmss>.xml
string fileName = $"{mediaName}_{fileTimestamp}.xml";
string filePath  = Path.Combine(outputDir, fileName);

Console.WriteLine();
Console.WriteLine($"  Output file  : {filePath}");
Console.WriteLine($"  Lock phase 1 : {delayAfterCreate}s (empty + locked)");
Console.WriteLine($"  Lock phase 2 : {delayAfterWrite}s (written + locked)");
Console.WriteLine();

// Validate / create destination
try
{
    if (!Directory.Exists(outputDir))
        Directory.CreateDirectory(outputDir);
}
catch (Exception ex)
{
    Console.WriteLine($"[ERROR] Cannot access destination: {ex.Message}");
    return;
}

// --- File lifecycle ---

Log($"Creating file (exclusive lock): {filePath}");

FileStream fs;
try
{
    fs = new FileStream(filePath, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
}
catch (Exception ex)
{
    Console.WriteLine($"[ERROR] Cannot create file: {ex.Message}");
    return;
}

using (fs)
{
    Log($"File locked. Waiting {delayAfterCreate}s before writing...");
    await Task.Delay(TimeSpan.FromSeconds(delayAfterCreate));

    Log("Writing XML content...");
    string xml    = BuildXml(mediaName, creationTime);
    byte[] bytes  = Encoding.UTF8.GetBytes(xml);
    await fs.WriteAsync(bytes);
    await fs.FlushAsync();

    Log($"Content written. Waiting {delayAfterWrite}s before releasing lock...");
    await Task.Delay(TimeSpan.FromSeconds(delayAfterWrite));

    Log("Releasing file lock. Done.");
}

static void Log(string message) =>
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");

static string BuildXml(string mediaName, string creationTime) =>
    $"""
    <?xml version="1.0" encoding="utf-8"?>
    <mediaRecords>
      <media mediaName="{mediaName}" mediaType="Video" title="{mediaName}" origSOM="00:00:00;00">
        <properties>
          <classifications>
            <classification classification="Captions" category="False"/>
            <classification classification="Wings Required" category="False"/>
            <classification classification="Ticker Safe" category="True"/>
            <classification classification="Primary Language" category="en-US"/>
            <classification classification="SAP Language" category="en-US"/>
            <classification classification="Ratings" category="None"/>
            <classification classification="Ready for Air" category="False"/>
            <classification classification="Send To Remote" category="False"/>
            <classification classification="Ready for Archive" category="False"/>
            <classification classification="Evergreen" category="False"/>
            <classification classification="MediaType" category="Program"/>
            <classification classification="Global ID" category="None"/>
          </classifications>
        </properties>
        <mediaInstances>
          <mediaInstance mediaSetName="Nearline" version="1" origSOM="00:00:00;00"
                         directory="\\10.126.30.99\nfl-nas" filename="{mediaName}.mxf"
                         creationStartTime="{creationTime}" creationEndTime="{creationTime}">
            <properties>
              <audio>
                <tracks>
                  <track encoding="PCM"><tags><tag>Primary-L</tag></tags></track>
                  <track encoding="PCM"><tags><tag>Primary-R</tag></tags></track>
                  <track encoding="PCM"><tags><tag>Primary-C</tag></tags></track>
                  <track encoding="PCM"><tags><tag>Primary-LFE</tag></tags></track>
                  <track encoding="PCM"><tags><tag>Primary-LS</tag></tags></track>
                  <track encoding="PCM"><tags><tag>Primary-RS</tag></tags></track>
                  <track encoding="PCM"><tags><tag>SAP-LT</tag></tags></track>
                  <track encoding="PCM"><tags><tag>SAP-RT</tag></tags></track>
                </tracks>
                <groups>
                  <group name="Primary">
                    <tags><tag>Surround</tag></tags>
                    <tracks>
                      <track index="1"/>
                      <track index="2"/>
                      <track index="3"/>
                      <track index="4"/>
                      <track index="5"/>
                      <track index="6"/>
                    </tracks>
                  </group>
                  <group name="SAP">
                    <tags><tag>Stereo</tag></tags>
                    <tracks>
                      <track index="7"/>
                      <track index="8"/>
                    </tracks>
                  </group>
                </groups>
              </audio>
            </properties>
          </mediaInstance>
        </mediaInstances>
      </media>
    </mediaRecords>
    """;
