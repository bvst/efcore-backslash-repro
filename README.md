# EF Core `dotnet ef migrations add` backslash path bug on Linux

Minimal reproduction for a path separator bug in `dotnet-ef` on Linux.

When running `dotnet ef migrations add` on Linux, the EF Core tooling creates a directory with a literal backslash in its name (`bin\Debug/`) instead of the correct nested path (`bin/Debug/`). On Linux, `\` is a valid filename character, so this creates a separate directory rather than navigating into `bin/Debug/`.

This is the same root cause as [dotnet/efcore#36142](https://github.com/dotnet/efcore/issues/36142), which was fixed for `migrations bundle` in [PR #36750](https://github.com/dotnet/efcore/pull/36750). That PR noted "there might be other cases regressed" — this is one of them.

## Steps to reproduce

```bash
# Clone and restore
git clone https://github.com/bvst/efcore-backslash-repro.git
cd efcore-backslash-repro
dotnet restore src/Repro

# Run migrations add
dotnet ef migrations add Initial --project src/Repro

# Check for the bug
ls -d src/Repro/bin*
```

## Expected result

Only `src/Repro/bin/` exists (normal nested `bin/Debug/net10.0/` inside it).

## Actual result

Two entries exist:

```
src/Repro/bin          # correct nested directory
src/Repro/bin\Debug    # BUG: literal backslash in directory name
```

The `bin\Debug/net10.0/` directory contains EF Core's design-time BuildHost artifacts:

```
bin\Debug/net10.0/
├── BuildHost-net472/
└── BuildHost-netcore/
```

## Environment

- **OS**: WSL2 (Linux 6.6.87.2-microsoft-standard-WSL2)
- **.NET SDK**: 10.0.102
- **dotnet-ef**: 10.0.3
- **Target framework**: net10.0
- **EF Core provider**: Microsoft.EntityFrameworkCore.Sqlite 10.0.3

## Related issues

- [dotnet/efcore#36142](https://github.com/dotnet/efcore/issues/36142) — same bug for `migrations bundle` (fixed)
- [dotnet/efcore#36750](https://github.com/dotnet/efcore/pull/36750) — the fix PR (scoped to `migrations bundle` only)
