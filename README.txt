=====================================
  XML File Simulator
=====================================

PURPOSE
-------
Simulates a system that drops an XML media record file into a watched folder.
The file is created with an exclusive lock, content is written after a delay,
and the lock is released after a second delay — allowing you to test how another
application reacts to each phase (file appears, file is written, file is free).


REQUIREMENTS
------------
- Windows with .NET 8 Runtime installed
- Network access to the destination folder (if using a UNC path)


USAGE
-----
  XmlFileSimulator.exe [delayAfterCreate] [delayAfterWrite]

  delayAfterCreate  Seconds the file stays empty and locked before content is written.
                    Default: 5
  delayAfterWrite   Seconds the file stays locked after content is written before release.
                    Default: 5

EXAMPLES
--------
  XmlFileSimulator.exe
      Runs with default delays (5s + 5s).

  XmlFileSimulator.exe 10 30
      Holds the empty locked file for 10 seconds,
      then holds the written locked file for 30 seconds before releasing.

  XmlFileSimulator.exe 0 60
      Writes content immediately, then holds the lock for 60 seconds.


INTERACTIVE PROMPTS
-------------------
When the application starts it will ask two questions:

  1. Media Name
     Type any alphanumeric name (e.g. 26339 or MYMEDIA01) and press Enter.
     Leaving it blank picks a random name from the built-in sample list.

     The value you enter is used in the XML as:
       mediaName="<value>"
       title="<value>"
       filename="<value>.mxf"
       creationStartTime / creationEndTime  (host timestamp at execution time)

     A summary is shown before the file is created so you can verify the values.

  2. Output Folder
     Type a local path (e.g. C:\Drop) or a UNC path (e.g. \\server\share\drop).
     Leaving it blank writes to the current directory.
     The OS must already have read/write access to that location.


OUTPUT FILE
-----------
The XML file is named:  <mediaName>_<yyyyMMddHHmmss>.xml

  Example:  26339_20260618143512.xml

The timestamp in the filename ensures repeated runs with the same media name
never overwrite a previous file.


FILE LIFECYCLE (what the tested application will observe)
---------------------------------------------------------
  Phase 1 — File created, empty, exclusively locked     [delayAfterCreate seconds]
  Phase 2 — Content written, still exclusively locked   [delayAfterWrite seconds]
  Phase 3 — Lock released, file fully accessible


XML STRUCTURE (sample)
----------------------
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
