# zipme

Minimal CLI to create a zip from a folder.

Usage
- Required: --source <PATH> or -s <PATH>
- Optional: --dest <PATH> or -d <PATH>
- Help: --help or -h

Examples
- Zip to default location (beside source):
  zipme --source "C:\Users\Doe\Documents\Test"

- Zip to a specific destination:
  zipme --source "C:\Data" --dest "D:\Backups"

Notes
- Positional arguments are not supported — flags are required.
- --source/-s is mandatory; --dest/-d is optional.