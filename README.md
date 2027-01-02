# .NET Frontier

**Discover what's possible with .NET beyond the conventional.**

.NET runs plenty of enterprise backends, web APIs, and business applications. People also use it to build operating systems, compilers, native applications, games, embedded systems, and things nobody expected to see written in C#.

.NET Frontier is a curated collection of those projects. It doesn't try to list everything, only what's interesting, and generally before version 1.0.

**[Suggest a project](https://github.com/xakpc/dotnet-frontier/issues/new?template=01_suggest_project.yml)** · **[Contribute](CONTRIBUTING.md)** · **[Follow @xakpc](https://x.com/xakpc)**

## Contents

- [Compilers & Runtimes](#compilers--runtimes)
- [NativeAOT & WebAssembly](#nativeaot--webassembly)
- [UI & Desktop](#ui--desktop)
- [Operating Systems & Bare Metal](#operating-systems--bare-metal)
- [Graduated](#graduated)
- [What belongs here?](#what-belongs-here)
- [Contributing](#contributing)
- [About](#about)
- [License](#license)

## Compilers & Runtimes

| Project | Description | Version | Last activity |
|---|---|---|---|
| [NetWasm](https://github.com/zion-sati/NetWasm) | Independent C# to WebAssembly compiler and runtime, with its own core library and garbage collector. | ![Version](https://img.shields.io/github/v/release/zion-sati/NetWasm?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/zion-sati/NetWasm?label=) |
| [zero-csharp](https://github.com/OnurGumus/zero-csharp) | C# and F# without a managed runtime or garbage collector, built on bflat's zero mode, with targets from Linux to UEFI and the Commodore 64. | ![Version](https://img.shields.io/nuget/v/ZeroCSharp.Templates?label=) | ![Last activity](https://img.shields.io/github/last-commit/OnurGumus/zero-csharp?label=) |
| [NetCrane](https://github.com/sebastienros/netcrane) | Ahead-of-time compiler that turns .NET IL into native executables through Cranelift instead of RyuJIT or LLVM. | ![Version](https://img.shields.io/github/v/release/sebastienros/netcrane?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/sebastienros/netcrane?label=) |

## NativeAOT & WebAssembly

| Project | Description | Version | Last activity |
|---|---|---|---|
| [.NET NativeAOT for WASM](https://github.com/dotnet/runtime/issues/132798) | Bringing NativeAOT compilation to WebAssembly as part of the .NET platform. | Planned for .NET 12 | ![Last activity](https://img.shields.io/github/issues/detail/last-update/dotnet/runtime/132798?label=) |
| [SharpFlare](https://github.com/sebastienros/SharpFlare) | Cloudflare Workers in C#, compiled ahead of time to standalone WebAssembly. | ![Version](https://img.shields.io/github/v/release/sebastienros/SharpFlare?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/sebastienros/SharpFlare?label=) |

## UI & Desktop

| Project | Description | Version | Last activity |
|---|---|---|---|
| [NetWasm.UI](https://github.com/matengo/NetWasm.UI) | Signal-driven browser UI framework for C#, compiled with NetWasm and inspired by Solid and Svelte. | ![Version](https://img.shields.io/github/v/release/matengo/NetWasm.UI?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/matengo/NetWasm.UI?label=) |
| [AwAUI](https://github.com/AwAUI/AwAUI) | Cross-platform UI engine in pure C#, with its own renderer, CSS styling, and built-in DevTools. | ![Version](https://img.shields.io/github/v/release/AwAUI/AwAUI?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/AwAUI/AwAUI?label=) |
| [MewUI](https://github.com/aprillz/MewUI) | Cross-platform, code-first UI framework designed for NativeAOT. | ![Version](https://img.shields.io/github/v/release/aprillz/MewUI?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/aprillz/MewUI?label=) |
| [LibreWPF](https://github.com/wieslawsoltes/LibreWPF) | Cross-platform port of WPF that keeps existing source and XAML and renders through WebGPU. | ![Version](https://img.shields.io/nuget/vpre/LibreWPF.Sdk?label=) | ![Last activity](https://img.shields.io/github/last-commit/wieslawsoltes/LibreWPF?label=) |
| [OpenAvalon](https://github.com/lextudio/openavalon) | LibreWPF distribution that compiles XAML to C#, with early NativeAOT, iOS, and Android support. | No release | ![Last activity](https://img.shields.io/github/last-commit/lextudio/openavalon?label=) |
| [CushtyUI](https://github.com/Geevo/CushtyUI) | Cross-platform C# UI framework built for NativeAOT that draws its own controls directly with Direct3D, Vulkan, OpenGL ES, or Metal. | ![Version](https://img.shields.io/nuget/vpre/CushtyUI?label=) | ![Last activity](https://img.shields.io/github/last-commit/Geevo/CushtyUI?label=) |
| [Goo](https://github.com/obselate/goo) | Declarative .NET UI framework that lets you build interfaces in code without XAML and renders them with Vulkan, Metal, or WebGPU. | ![Version](https://img.shields.io/github/v/release/obselate/goo?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/obselate/goo?label=) |

## Operating Systems & Bare Metal

| Project | Description | Version | Last activity |
|---|---|---|---|
| [Basalt](https://github.com/obselate/Basalt) | Capability-based microkernel operating system for x86_64 and ARM64, with a C# kernel and G# system services compiled with NativeAOT. | ![Version](https://img.shields.io/github/v/release/obselate/Basalt?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/obselate/Basalt?label=) |
| [cs-linux](https://github.com/guitarrapc/cs-linux) | Real Linux kernel translated to C# that runs Linux programs and container images inside a .NET process. | ![Version](https://img.shields.io/nuget/vpre/CsLinux?label=) | ![Last activity](https://img.shields.io/github/last-commit/guitarrapc/cs-linux?label=) |
| [Melody OS](https://github.com/XenoAtom/XenoAtom.Melody) | Linux-based operating system that runs a NativeAOT-compiled C# program as PID 1 and manages system services in .NET. | No release | ![Last activity](https://img.shields.io/github/last-commit/XenoAtom/XenoAtom.Melody?label=) |

## Graduated

These projects are past 1.0, so they're no longer on the frontier.

| Project | Description | Version | Last activity |
|---|---|---|---|
| [Cosmos](https://github.com/CosmosOS/Cosmos) | Operating system construction kit for managed languages, rebuilt on NativeAOT in its third generation. | ![Version](https://img.shields.io/github/v/release/CosmosOS/Cosmos?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/CosmosOS/Cosmos?label=) |
| [Sandvisor](https://github.com/JerryLinLinLin/sandvisor) | Windows 11 sandbox that uses NativeAOT-compiled C# services to manage virtual machines and display guest apps as individual windows on the host desktop. | ![Version](https://img.shields.io/github/v/release/JerryLinLinLin/sandvisor?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/JerryLinLinLin/sandvisor?label=) |
| [Odinson](https://github.com/zion-sati/Odinson) | C# source generator that builds a reflection-free JSON reader and writer for each annotated type and matches property names directly against UTF-8 bytes. | ![Version](https://img.shields.io/github/v/release/zion-sati/Odinson?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/zion-sati/Odinson?label=) |
| [WinUI.CodeEditor](https://github.com/xakpc/WinUI.CodeEditor) | WinUI 3 code editor that lays out only lines near the viewport on a single Win2D surface and lets apps embed XAML controls between lines. | ![Version](https://img.shields.io/github/v/release/xakpc/WinUI.CodeEditor?include_prereleases&label=) | ![Last activity](https://img.shields.io/github/last-commit/xakpc/WinUI.CodeEditor?label=) |

## What belongs here?

Generally, pre-1.0 projects that:

- Push .NET into new or unconventional domains.
- Explore interesting technical approaches.
- Challenge assumptions about what C# and .NET can do.
- Advance the ecosystem beyond established solutions.

Experimental projects, prototypes, and early-stage research are welcome. A project doesn't need to be production-ready or have thousands of GitHub stars to be interesting.

Once a project releases 1.0, it usually moves to [Graduated](#graduated). A weekly check looks for new 1.0 releases and for projects that have gone quiet.

## Contributing

Know a project that belongs here? [Open an issue](https://github.com/xakpc/dotnet-frontier/issues/new/choose) or submit a pull request.

Include the project name, a link, a short description, and what makes it interesting. The [contributing guide](CONTRIBUTING.md) has the entry format.

Self-promotion is welcome, provided the project fits the scope.

## About

Curated by [Pavel Osadchuk](https://xakpc.dev), a .NET developer.

Follow [@xakpc](https://x.com/xakpc) for new discoveries, project spotlights, and visual roundups.

Independent, community-driven, and not affiliated with Microsoft or the .NET Foundation.

## License

The contents of this list are released under [CC0 1.0](LICENSE). Listed projects have their own licenses.
